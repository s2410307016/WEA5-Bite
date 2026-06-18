using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Interfaces
{
    public interface IMenuDaoAsync
    {
        Task<List<Menu>> FindByRestaurantIdAsync(int restaurantId);
        Task<Menu?> FindByIdAsync(int restaurantId, int menuId);
        Task<Menu?> FindByTitleAsync(int restaurantId, string title);
        Task CreateAsync(int restaurantId, Menu menu);
        Task<Menu> CreateWithItemsAsync(int restaurantId, Menu menu);
        Task<bool> UpdateTitleAsync(int restaurantId, int menuId, string title);
        Task<bool> UpdateAsync(int restaurantId, int menuId, string title, IEnumerable<MenuItem> items);
        Task<bool> DeleteAsync(int restaurantId, int menuId);
    }
}

        //Task ReplaceItemsAsync(int restaurantId, int menuId, IEnumerable<MenuItem> items);