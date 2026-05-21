using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;

namespace BITE.Infrastructure.Dal.Ado
{
    internal class AdoCustomerDao(IConnectionFactory connectionFactory) : ICustomerDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        private Customer MapCustomerToRow(IDataRecord row)
        {
            return new Customer
            {
                Id = (int)row["Id"],
                Phone = (string)row["Phone"],
                Email = (string)row["Email"]
            };
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            const string sql = """
                insert into Customer (Phone, Email)
                output inserted.Id
                values (@Phone, @Email)
                """;

            int id = await template.ExecuteScalarAsync<int>(sql, new QueryParameter("@Phone", customer.Phone), new QueryParameter("@Email", customer.Email));

            customer.Id = id;

            return customer;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "delete from Customer where Id = @Id";

            int affectedRows = await template.ExecuteAsync(sql, new QueryParameter("@Id", id));
        
            return (affectedRows > 0);
        }

        public async Task<IEnumerable<Customer>> FindAllAsync()
        {
            const string sql = """
                select Id, Phone, Email from Customer
                """;

            return await template.QueryAsync(sql, MapCustomerToRow);
        }

        public async Task<Customer?> FindCustomerByIdAsync(int id)
        {
            const string sql = """
                select Id, Phone, Email from Customer where Id = @Id
                """;

            return await template.QuerySingleAsync(sql, MapCustomerToRow, new QueryParameter("@Id", id));
        }

        public async Task<bool> UpdateAsync(Customer customer)
        {
            const string sql = """
                update Customer
                set Phone = @Phone, Email = @Email
                where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", customer.Id),
                new QueryParameter("@Phone", customer.Phone),
                new QueryParameter("@Email", customer.Email));

            return (affectedRows > 0);
        }
    }
}
