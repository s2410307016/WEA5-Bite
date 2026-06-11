using BITE.Application.Results;
using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Application.Interfaces
{
    public interface IMenuLogic
    {
        Task<LogicResultGeneric<Menu>> CreateMenuAsync(int restaurantId, Menu menu);
        Task<Menu> CreateMenuWithItemsAsync(int restaurantId, Menu menu);
        Task<Menu?> FindMenuByIdAsync(int restaurantId, int menuId);
        Task<IEnumerable<Menu>> FindMenusByRestaurantIdAsync(int restaurantId);
        Task<bool> UpdateMenuAsync(Menu menu);
        Task<bool> DeleteMenuAsync(int menuId);
        Task<bool> ReplaceMenuItemsAsync(int menuId, IEnumerable<MenuItem> menuItems);
    }
}
