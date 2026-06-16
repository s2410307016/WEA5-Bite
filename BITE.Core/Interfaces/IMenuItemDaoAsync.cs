using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IMenuItemDaoAsync
    {
        Task<IEnumerable<MenuItem>> FindAllAsync();
        Task<IEnumerable<MenuItem>> FindByMenuIdAsync(int menuId);
        Task<MenuItem?> FindByIdAsync(int restaurant, int id);
        Task<List<MenuItem>> FindByIdsAsync(int restaurant, IEnumerable<int> ids);

        Task<MenuItem> CreateAsync(int menuId, MenuItem menuItem);
        Task<bool> UpdateAsync(MenuItem menuItem);
        Task<bool> DeleteAsync(int id);

        Task ReplaceCategoriesAsync(int menuItemId, IEnumerable<int> categoryIds);
        Task ReplaceIngredientsAsync(int menuItemId, IEnumerable<string> ingredientNames);
    }
}