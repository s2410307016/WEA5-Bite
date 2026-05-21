using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    public interface ICustomerDaoAsync
    {
        Task<Customer> CreateAsync(Customer customer);
        Task<IEnumerable<Customer>> FindAllAsync();
        Task<Customer?> FindCustomerByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(Customer customer);
    }
}
