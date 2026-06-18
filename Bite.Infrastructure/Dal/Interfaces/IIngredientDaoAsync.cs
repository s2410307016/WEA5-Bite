using BITE.Core.Entities;

namespace BITE.Infrastructure.Interfaces
{
    public interface IIngredientDaoAsync
    {
        Task<IEnumerable<Ingredient>> FindByMenuItemIdAsync(int menuItemId);
        Task<Ingredient?> FindByIdAsync(int menuItemId, int ingredientId);
        Task<Ingredient> CreateAsync(int menuItemId, Ingredient ingredient);
        Task<bool> UpdateAsync(Ingredient ingredient);
        Task<bool> DeleteAsync(int id);
    }
}