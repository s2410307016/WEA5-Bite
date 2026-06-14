using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    public interface ICategoryDaoAsync
    {
        Task<IEnumerable<Category>> FindByRestaurantIdAsync(int restaurantId);
        Task<Category?> FindByIdAsync(int id);
        Task<Category?> FindByRestaurantIdAndCategoryIdAsync(int restaurantId, int categoryId);

        Task<Category> CreateAsync(int restaurantId, Category category);
        Task<bool> UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<Category>> FindByMenuItemIdAsync(int menuItemId);
        Task<bool> AddToMenuItemAsync(int menuItemId, int categoryId);
        Task<bool> RemoveFromMenuItemAsync(int menuItemId, int categoryId);
        Task<bool> ReplaceForMenuItemAsync(int menuItemId, IEnumerable<int> categoryIds);
    }
}
