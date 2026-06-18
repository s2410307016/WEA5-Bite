using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IMenuItemDaoAsync
    {
        Task<IEnumerable<MenuItem>> FindAllAsync();

        Task<IEnumerable<MenuItem>> FindByMenuIdAsync(int restaurantId, int menuId);

        Task<MenuItem?> FindByIdAsync(int restaurantId, int menuId, int menuItemId);

        Task<List<MenuItem>> FindByIdsAsync(int restaurantId, IEnumerable<int> ids);

        Task<MenuItem> CreateAsync(int restaurantId, int menuId, MenuItem menuItem);

        Task<bool> UpdateAsync(int restaurantId, int menuId, int menuItemId, MenuItem menuItem);

        Task<bool> DeleteAsync(int restaurantId, int menuId, int menuItemId);
    }
}