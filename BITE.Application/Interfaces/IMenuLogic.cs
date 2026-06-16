using BITE.Application.Results;
using BITE.Core.Entities;

namespace BITE.Application.Interfaces
{
    public interface IMenuLogic
    {
        Task<LogicResultGeneric<List<Menu>>> FindMenusByRestaurantIdAsync(int restaurantId);
        Task<LogicResultGeneric<Menu>> FindMenuByIdAsync(int restaurantId, int menuId);
        Task<LogicResultGeneric<Menu>> CreateMenuAsync(int restaurantId, Menu menu);
        Task<LogicResultGeneric<Menu>> CreateMenuWithItemsAsync(int restaurantId, Menu menu);
        Task<LogicResult> UpdateMenuTitleAsync(int restaurantId, int menuId, string title);
        Task<LogicResult> UpdateMenuAsync(int restaurantId, int menuId, Menu menu);
        Task<LogicResult> DeleteMenuAsync(int restaurantId, int menuId);
    }
}
