using BITE.Application.Results;
using BITE.Core.Entities;

public interface IMenuItemsLogic
{
    Task<LogicResultGeneric<IEnumerable<MenuItem>>> GetAllMenuItemsAsync(int restaurantId, int menuId);

    Task<LogicResultGeneric<MenuItem>> GetMenuItemByIdAsync(int restaurantId, int menuId, int menuItemId);

    Task<LogicResultGeneric<MenuItem>> CreateMenuItemAsync(int restaurantId, int menuId, MenuItem menuItem);

    Task<LogicResult> UpdateMenuItemAsync(int restaurantId, int menuId, int menuItemId, MenuItem menuItem);

    Task<LogicResult> DeleteMenuItemAsync(int restaurantId, int menuId, int menuItemId);
}