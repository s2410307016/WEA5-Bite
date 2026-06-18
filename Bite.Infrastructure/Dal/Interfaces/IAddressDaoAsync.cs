using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Interfaces
{
    public interface IAddressDaoAsync
    {
        Task<Address?> FindByRestaurantIdAsync(int restaurantId);
        Task<Address?> FindByIdAsync(int id);
        Task<Address> CreateAsync(int restaurantId, Address address);
        Task<bool> UpdateAsync(Address address);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateByRestaurantIdAsync(int restaurantId, Address address);
    }
}
