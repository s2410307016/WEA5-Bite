using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Interfaces
{
    public interface IRestaurantDaoAsync
    {
        Task<IEnumerable<Restaurant>> FindAllAsync();
        Task<Restaurant?> FindByIdAsync(int id);
        Task<Restaurant> CreateAsync(Restaurant restaurant);
        Task<bool> UpdateAsync(Restaurant restaurant);
        Task<bool> DeleteAsync(int id);
    }
}
