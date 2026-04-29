using BITE.Core.Entities;
using BITE.Core.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoRestaurantDao(string connectionString) : IRestaurantDao
    {
        public Restaurant Create(Restaurant restaurant)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Restaurant> FindAll()
        {
            var result = new List<Restaurant>();

            using var connection = new SqlConnection(connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "select * from Restaurant";

            using var reader = command.ExecuteReader();

            while (reader.Read()) {
                var Restaurant = new Restaurant
                {
                    Id = (int)reader["Id"],
                    OwnerId = (int)reader["OwnerId"],
                    Name = (string)reader["Name"],
                    Phone = reader["Phone"] as string,
                    Email = reader["Email"] as string,
                    WebhookUrl = (string)reader["WebHookUrl"],
                    ImageUrl = reader["ImageUrl"] as string,

                    Address = new Address
                    {
                        
                        Country = (string)reader[""]
                    }



                };

        }

        public Restaurant? FindById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(Restaurant restaurant)
        {
            throw new NotImplementedException();
        }
    }
}
