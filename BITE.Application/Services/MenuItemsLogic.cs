using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services
{
    public class MenuItemsLogic(
        IMenuDaoAsync menuDao,
        IMenuItemDaoAsync menuItemDao) : IMenuItemsLogic
    {
        public async Task<LogicResultGeneric<IEnumerable<MenuItem>>> GetAllMenuItemsAsync(
            int restaurantId,
            int menuId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<IEnumerable<MenuItem>>
                    .InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menuId <= 0)
            {
                return LogicResultGeneric<IEnumerable<MenuItem>>
                    .InvalidInput("Menu ID must be greater than zero.");
            }

            var menu = await menuDao.FindByIdAsync(restaurantId, menuId);

            if (menu is null)
            {
                return LogicResultGeneric<IEnumerable<MenuItem>>
                    .NotFound("Menu does not exist.");
            }

            var menuItems = await menuItemDao.FindByMenuIdAsync(
                restaurantId,
                menuId);

            return LogicResultGeneric<IEnumerable<MenuItem>>.Success(menuItems);
        }

        public async Task<LogicResultGeneric<MenuItem>> GetMenuItemByIdAsync(
            int restaurantId,
            int menuId,
            int menuItemId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menuId <= 0)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("Menu ID must be greater than zero.");
            }

            if (menuItemId <= 0)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("MenuItem ID must be greater than zero.");
            }

            var menuItem = await menuItemDao.FindByIdAsync(
                restaurantId,
                menuId,
                menuItemId);

            if (menuItem is null)
            {
                return LogicResultGeneric<MenuItem>
                    .NotFound("MenuItem does not exist.");
            }

            return LogicResultGeneric<MenuItem>.Success(menuItem);
        }

        public async Task<LogicResultGeneric<MenuItem>> CreateMenuItemAsync(
            int restaurantId,
            int menuId,
            MenuItem menuItem)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menuId <= 0)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("Menu ID must be greater than zero.");
            }

            if (menuItem is null)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("MenuItem is required.");
            }

            if (string.IsNullOrWhiteSpace(menuItem.Name))
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("MenuItem name is required.");
            }

            if (menuItem.Price < 0)
            {
                return LogicResultGeneric<MenuItem>
                    .InvalidInput("Price must not be negative.");
            }

            var menu = await menuDao.FindByIdAsync(restaurantId, menuId);

            if (menu is null)
            {
                return LogicResultGeneric<MenuItem>
                    .NotFound("Menu does not exist.");
            }

            menuItem.Name = menuItem.Name.Trim();

            menuItem.Description = string.IsNullOrWhiteSpace(menuItem.Description)
                ? null
                : menuItem.Description.Trim();

            menuItem.MenuId = menuId;

            // Wird hier bewusst nicht mitgespeichert.
            menuItem.Ingredients = [];
            menuItem.Categories = [];

            var createdMenuItem = await menuItemDao.CreateAsync(
                restaurantId,
                menuId,
                menuItem);

            return LogicResultGeneric<MenuItem>.Success(createdMenuItem);
        }

        public async Task<LogicResult> UpdateMenuItemAsync(
            int restaurantId,
            int menuId,
            int menuItemId,
            MenuItem menuItem)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menuId <= 0)
            {
                return LogicResult.InvalidInput("Menu ID must be greater than zero.");
            }

            if (menuItemId <= 0)
            {
                return LogicResult.InvalidInput("MenuItem ID must be greater than zero.");
            }

            if (menuItem is null)
            {
                return LogicResult.InvalidInput("MenuItem is required.");
            }

            if (string.IsNullOrWhiteSpace(menuItem.Name))
            {
                return LogicResult.InvalidInput("MenuItem name is required.");
            }

            if (menuItem.Price < 0)
            {
                return LogicResult.InvalidInput("Price must not be negative.");
            }

            menuItem.Id = menuItemId;
            menuItem.MenuId = menuId;
            menuItem.Name = menuItem.Name.Trim();

            menuItem.Description = string.IsNullOrWhiteSpace(menuItem.Description)
                ? null
                : menuItem.Description.Trim();

            // Wird hier bewusst ignoriert.
            menuItem.Ingredients = [];
            menuItem.Categories = [];

            bool updated = await menuItemDao.UpdateAsync(
                restaurantId,
                menuId,
                menuItemId,
                menuItem);

            if (!updated)
            {
                return LogicResult.NotFound("MenuItem does not exist.");
            }

            return LogicResult.Success();
        }

        public async Task<LogicResult> DeleteMenuItemAsync(
            int restaurantId,
            int menuId,
            int menuItemId)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (menuId <= 0)
            {
                return LogicResult.InvalidInput("Menu ID must be greater than zero.");
            }

            if (menuItemId <= 0)
            {
                return LogicResult.InvalidInput("MenuItem ID must be greater than zero.");
            }

            bool deleted = await menuItemDao.DeleteAsync(
                restaurantId,
                menuId,
                menuItemId);

            if (!deleted)
            {
                return LogicResult.NotFound("MenuItem does not exist.");
            }

            return LogicResult.Success();
        }
    }
}