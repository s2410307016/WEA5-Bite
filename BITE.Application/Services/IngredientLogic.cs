using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services
{
    public class IngredientLogic(
        IIngredientDaoAsync ingredientDao,
        IMenuItemDaoAsync menuItemDao,
        IMenuDaoAsync menuDao,
        IRestaurantDaoAsync restaurantDao) : IIngredientLogic
    {
        public async Task<IEnumerable<Ingredient>> GetAllIngredientsAsync(int restaurantId, int menuId, int menuItemId)
        {
            if (restaurantId <= 0 || menuId <= 0 || menuItemId <= 0)
            {
                return [];
            }

            bool menuItemValid = await MenuItemBelongsToMenuAndRestaurantAsync(restaurantId, menuId, menuItemId);

            if (!menuItemValid)
            {
                return [];
            }

            return await ingredientDao.FindByMenuItemIdAsync(menuItemId);
        }

        public async Task<LogicResultGeneric<Ingredient>> GetIngredientById(int restaurantId, int menuId, int menuItemId, int ingredientId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput("Invalid restaurant ID.");
            }

            if (menuId <= 0)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput("Invalid menu ID.");
            }

            if (menuItemId <= 0)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput("Invalid menu item ID.");
            }

            var ingredient = await ingredientDao.FindByIdAsync(menuItemId, ingredientId);

            if (ingredient is null)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput("Ingredient must not be null.");
            }

            return LogicResultGeneric<Ingredient>.Success(ingredient);
        }

        public async Task<LogicResultGeneric<Ingredient>> CreateIngredientAsync(int restaurantId, int menuId, int menuItemId, Ingredient ingredient)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput(
                    "Invalid restaurant ID.");
            }

            if (menuId <= 0)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput(
                    "Invalid menu ID.");
            }

            if (menuItemId <= 0)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput(
                    "Invalid menu item ID.");
            }

            if (ingredient is null)
            {
                return LogicResultGeneric<Ingredient>.InvalidInput(
                    "Ingredient must not be null.");
            }

            if (string.IsNullOrWhiteSpace(ingredient.Name))
            {
                return LogicResultGeneric<Ingredient>.InvalidInput(
                    "Ingredient name must not be empty.");
            }

            bool menuItemValid = await MenuItemBelongsToMenuAndRestaurantAsync(restaurantId, menuId, menuItemId);

            if (!menuItemValid)
            {
                return LogicResultGeneric<Ingredient>.NotFound(
                    "MenuItem does not belong to this menu or restaurant.");
            }

            ingredient.MenuItemId = menuItemId;

            Ingredient createdIngredient = await ingredientDao.CreateAsync(menuItemId, ingredient);

            return LogicResultGeneric<Ingredient>.Success(createdIngredient);
        }

        public async Task<LogicResult> UpdateIngredientAsync(int restaurantId, int menuId, int menuItemId, int ingredientId, Ingredient ingredient)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Invalid restaurant ID.");
            }

            if (menuId <= 0)
            {
                return LogicResult.InvalidInput("Invalid menu ID.");
            }

            if (menuItemId <= 0)
            {
                return LogicResult.InvalidInput("Invalid menu item ID.");
            }

            if (ingredientId <= 0)
            {
                return LogicResult.InvalidInput("Invalid ingredient ID.");
            }

            if (ingredient is null)
            {
                return LogicResult.InvalidInput("Ingredient must not be null.");
            }

            if (string.IsNullOrWhiteSpace(ingredient.Name))
            {
                return LogicResult.InvalidInput(
                    "Ingredient name must not be empty.");
            }

            bool menuItemValid = await MenuItemBelongsToMenuAndRestaurantAsync(restaurantId, menuId, menuItemId);

            if (!menuItemValid)
            {
                return LogicResult.NotFound(
                    "MenuItem does not belong to this menu or restaurant.");
            }

            Ingredient? existingIngredient =
                await ingredientDao.FindByIdAsync(menuItemId, ingredientId);

            if (existingIngredient is null)
            {
                return LogicResult.NotFound("Ingredient does not exist.");
            }

            if (existingIngredient.MenuItemId != menuItemId)
            {
                return LogicResult.NotFound(
                    "Ingredient does not belong to this menu item.");
            }

            existingIngredient.Name = ingredient.Name;

            bool updated = await ingredientDao.UpdateAsync(existingIngredient);

            if (!updated)
            {
                return LogicResult.Conflict("Ingredient could not be updated.");
            }

            return LogicResult.Success();
        }

        public async Task<LogicResult> DeleteIngredientAsync(int restaurantId, int menuId, int menuItemId, int ingredientId)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Invalid restaurant ID.");
            }

            if (menuId <= 0)
            {
                return LogicResult.InvalidInput("Invalid menu ID.");
            }

            if (menuItemId <= 0)
            {
                return LogicResult.InvalidInput("Invalid menu item ID.");
            }

            if (ingredientId <= 0)
            {
                return LogicResult.InvalidInput("Invalid ingredient ID.");
            }

            bool menuItemValid = await MenuItemBelongsToMenuAndRestaurantAsync(restaurantId, menuId, menuItemId);

            if (!menuItemValid)
            {
                return LogicResult.NotFound(
                    "MenuItem does not belong to this menu or restaurant.");
            }

            Ingredient? ingredient = await ingredientDao.FindByIdAsync(menuItemId, ingredientId);

            if (ingredient is null)
            {
                return LogicResult.NotFound("Ingredient does not exist.");
            }

            if (ingredient.MenuItemId != menuItemId)
            {
                return LogicResult.NotFound(
                    "Ingredient does not belong to this menu item.");
            }

            bool deleted = await ingredientDao.DeleteAsync(ingredientId);

            if (!deleted)
            {
                return LogicResult.Conflict("Ingredient could not be deleted.");
            }

            return LogicResult.Success();
        }

        private async Task<bool> MenuItemBelongsToMenuAndRestaurantAsync(int restaurantId, int menuId, int menuItemId)
        {
            Restaurant? restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return false;
            }

            Menu? menu = await menuDao.FindByIdAsync(restaurantId, menuId);

            if (menu is null)
            {
                return false;
            }

            if (menu.RestaurantId != restaurantId)
            {
                return false;
            }

            MenuItem? menuItem = await menuItemDao.FindByIdAsync(restaurantId, menuId, menuItemId);

            if (menuItem is null)
            {
                return false;
            }

            if (menuItem.MenuId != menuId)
            {
                return false;
            }

            return true;
        }
    }
}