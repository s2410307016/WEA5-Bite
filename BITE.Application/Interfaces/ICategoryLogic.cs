using BITE.Application.Results;
using BITE.Core.Entities;

namespace BITE.Application.Interfaces
{
    public interface ICategoryLogic
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync(int restaurantId);
        Task<LogicResultGeneric<Category>> CreateCategoryAsync(int restaurantId, Category category);
        Task<LogicResult> UpdateCategoryAsync(int restaurantId, int categoryId, Category category);
        Task<LogicResult> DeleteCategoryAsync(int restaurantId, int categoryId);
        Task<IEnumerable<Category>> GetCategoriesForMenuItemAsync(int restaurantId, int menuId, int menuItemId);
        Task<LogicResult> ReplaceCategoriesForMenuItemAsync(int restaurantId, int menuId, int menuItemId, IEnumerable<int> categoryIds);
        Task<LogicResultGeneric<Category>> GetCategoryByIdAsync(int restaurantId,int categoryId);
    }
}