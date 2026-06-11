using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    public interface IMenuDaoAsync
    {
        Task<IEnumerable<Menu>> FindByRestaurantIdAsync(int restaurantId);
        Task<Menu?> FindByIdAsync(int id);
        Task<Menu?> FindByTitleAsync(string title);
        Task CreateAsync(int restaurantId, Menu menu);
        Task<Menu> CreateWithItemsAsync(int restaurantId, Menu menu);
        Task<bool> ReplaceItemsAsync(int menuId, IEnumerable<MenuItem> items);
        Task<bool> UpdateAsync(Menu menu);
        Task<bool> DeleteAsync(int id);
    }
}
