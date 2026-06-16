using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface ICategoryDaoAsync
    {
        Task<IEnumerable<Category>> FindByRestaurantIdAsync(int restaurantId);
        Task<Category?> FindByRestaurantIdAndCategoryIdAsync(int restaurantId, int categoryId);
        Task<Category?> FindByIdAsync(int categoryId);
        Task<Category> CreateAsync(int restaurantId, Category category);
        Task<bool> UpdateAsync(int restaurantId, int categoryId, Category category);
        Task<bool> DeleteAsync(int restaurantId, int categoryId);
        Task<IEnumerable<Category>> FindByMenuItemIdAsync(int restaurantId, int menuId, int menuItemId);
        Task<bool> ReplaceForMenuItemAsync(int restaurantId, int menuId, int menuItemId, IEnumerable<int> categoryIds);
    }
}