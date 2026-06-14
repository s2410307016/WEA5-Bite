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
        Task<LogicResult> UpdateMenuAsync(int restaurantId, int menuId, Menu menu);
        Task<LogicResult> UpdateMenuTitleAsync(int restaurantId, int menuId, string title);
        Task<bool> DeleteMenuAsync(int restaurantId, int menuId);
        Task<LogicResult> ReplaceMenuItemsAsync(int restaurantId, int menuId, IEnumerable<MenuItem> menuItems);
    }
}
