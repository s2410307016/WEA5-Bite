using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Application.Services
{
    internal class MenuLogic(IRestaurantDaoAsync restaurantDao, IMenuDaoAsync menuDao) : IMenuLogic
    {
        public async Task<LogicResultGeneric<Menu>> CreateMenuAsync(int restaurantId, Menu menu)
        {

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant == null)
            {
                return LogicResultGeneric<Menu>.NotFound("Restaurant does not exist.");

            }

            var existingMenu = await menuDao.FindByTitleAsync(menu.Title);

            if (existingMenu != null)
            {
                return LogicResultGeneric<Menu>.AlreadyExists("Menu with this title already exists.");
            }

            await menuDao.CreateAsync(restaurantId, menu);

            return LogicResultGeneric<Menu>.Success();
        }
        
        public async Task<Menu> CreateMenuWithItemsAsync(int restaurantId, Menu menu)
        {
            return await menuDao.CreateWithItemsAsync(restaurantId, menu);
        }
        
        public async Task<Menu?> FindMenuByIdAsync(int restaurant, int menuId)
        {
            return await menuDao.FindByIdAsync(menuId);
        }
        
        public async Task<IEnumerable<Menu>> FindMenusByRestaurantIdAsync(int restaurantId)
        {
            return await menuDao.FindByRestaurantIdAsync(restaurantId);
        }
        
        public async Task<bool> UpdateMenuAsync(Menu menu)
        {
            return await menuDao.UpdateAsync(menu);
        }
        
        public async Task<bool> DeleteMenuAsync(int menuId)
        {
            return await menuDao.DeleteAsync(menuId);
        }
        
        public async Task<bool> ReplaceMenuItemsAsync(int menuId, IEnumerable<MenuItem> menuItems)
        {
            return await menuDao.ReplaceItemsAsync(menuId, menuItems);
        }
    }
}
