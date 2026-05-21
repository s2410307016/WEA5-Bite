using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    public interface ICategoryDaoAsync
    {
        Task<IEnumerable<Category>> FindAllAsync();
        Task<Category?> FindByIdAsync(int id);
        Task<IEnumerable<Category>> FindByMenuItemIdAsync(int menuItemId);
        Task<Category> CreateAsync(int menuItemId, Category category);
        Task<bool> AddToMenuItemAsync(int menuItemId, int categoryId);
        Task<bool> RemoveFromMenuItemAsync(int menuItemId, int categoryId);
        Task<bool> ReplaceForMenuItemAsync(int menuItemId, IEnumerable<int> categoryIds);
        Task<bool> UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);
    }
}
