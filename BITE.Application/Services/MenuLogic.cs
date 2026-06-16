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
    public class MenuLogic(IRestaurantDaoAsync restaurantDao,
                           IMenuDaoAsync menuDao) : IMenuLogic
    {

        public async Task<LogicResultGeneric<List<Menu>>> FindMenusByRestaurantIdAsync(int restaurantId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<List<Menu>>.InvalidInput($"Restaurant with ID {restaurantId} does not exist.");
            }

            var menus = await menuDao.FindByRestaurantIdAsync(restaurantId);

            return LogicResultGeneric<List<Menu>>.Success(menus);

        }

        public async Task<LogicResultGeneric<Menu>> CreateMenuAsync(int restaurantId, Menu menu)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Menu>.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menu is null)
            {
                return LogicResultGeneric<Menu>.InvalidInput("Menu is required.");
            }
            
            var title = menu.Title.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                return LogicResultGeneric<Menu>.InvalidInput("Menu title is required.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<Menu>.NotFound("Restaurant does not exist.");

            }

            var existingMenu = await menuDao.FindByTitleAsync(restaurantId, title);

            if (existingMenu is not null)
            {
                return LogicResultGeneric<Menu>.AlreadyExists("Menu with this title already exists.");
            }

            menu.Title = title;

            await menuDao.CreateAsync(restaurantId, menu);

            return LogicResultGeneric<Menu>.Success(menu);
        }

        public async Task<LogicResultGeneric<Menu>> CreateMenuWithItemsAsync(int restaurantId, Menu menu)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Menu>.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menu is null)
            {
                return LogicResultGeneric<Menu>.InvalidInput("Menu is required.");
            }

            var title = menu.Title.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                return LogicResultGeneric<Menu>.InvalidInput("Menu title is required.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<Menu>.NotFound("Restaurant does not exist.");

            }

            var existingMenu = await menuDao.FindByTitleAsync(restaurantId, title);

            if (existingMenu is not null)
            {
                return LogicResultGeneric<Menu>.AlreadyExists("Menu with this title already exists.");
            }

            menu.Title = title;

            await menuDao.CreateWithItemsAsync(restaurantId, menu);

            return LogicResultGeneric<Menu>.Success(menu);
        }

        public async Task<LogicResultGeneric<Menu>> FindMenuByIdAsync(int restaurantId, int menuId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Menu>.InvalidInput("Restaurant ID must be greater than zero.");
            }

            var menu = await menuDao.FindByIdAsync(restaurantId, menuId);

            if (menu is null)
            {
                return LogicResultGeneric<Menu>.NotFound("Menu does not exist.");
            }

            return LogicResultGeneric<Menu>.Success(menu);
        }

        public async Task<LogicResult> UpdateMenuTitleAsync(int restaurantId, int menuId, string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return LogicResult.InvalidInput("Title must not be empty.");
            }

            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Restaurant ID must be greater than zero.");
            }

            var existingMenu = await menuDao.FindByTitleAsync(restaurantId, title);

            if (existingMenu is not null)
            {
                return LogicResult.AlreadyExists("Menu with this title already exist.");
            }

            var updated = await menuDao.UpdateTitleAsync(restaurantId, menuId, title);

            if (!updated)
            {
                return LogicResult.NotFound("Menu does not exist.");
            }

            return LogicResult.Success();
        }

        public async Task<LogicResult> UpdateMenuAsync(int restaurantId, int menuId, Menu menu)
        {

            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menuId <= 0)
            {
                return LogicResult.InvalidInput("Menu ID must be greater than zero.");
            }

            if (menu is null)
            {
                return LogicResult.InvalidInput("Menu is required.");
            }

            if (string.IsNullOrWhiteSpace(menu.Title))
            {
                return LogicResult.InvalidInput("Title must not be empty.");
            }

            var existingMenu = await menuDao.FindByIdAsync(restaurantId, menuId);

            if (existingMenu is null)
            {
                return LogicResult.NotFound("Menu does not exist.");
            }

            var title = menu.Title.Trim();

            var menuWithSameTitle = await menuDao.FindByTitleAsync(restaurantId, title);

            if (menuWithSameTitle is not null && menuWithSameTitle.Id != menuId)
            {
                return LogicResult.AlreadyExists("A menu with this title already exists.");
            }

            menu.Id = menuId;
            menu.RestaurantId = restaurantId;
            menu.Title = title;
            menu.MenuItemList ??= [];

            foreach (var item in menu.MenuItemList)
            {
                item.MenuId = menuId;
            }

            bool updated = await menuDao.UpdateAsync(restaurantId, menuId, title, menu.MenuItemList);

            if(!updated)
            {
                return LogicResult.NotFound("Menu does not exist.");
            }
            return LogicResult.Success();
        }



        
        public async Task<LogicResult> ReplaceMenuItemsAsync(int restaurantId, int menuId, IEnumerable<MenuItem> menuItems)
        {
            if (!menuItems.Any())
            {
                return LogicResult.InvalidInput("List must contain at least one element.");
            }

            var menu = await menuDao.FindByIdAsync(restaurantId, menuId);

            if (menu is null)
            {
                return LogicResult.NotFound("Menu doesn't exist.");
            }

            await menuDao.ReplaceItemsAsync(restaurantId, menuId, menuItems);

            return LogicResult.Success();
        }








        public async Task<bool> DeleteMenuAsync(int restaurantId, int menuId)
        {
            return await menuDao.DeleteAsync(restaurantId, menuId);
        }

    }
}