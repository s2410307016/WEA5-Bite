using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IIngredientDaoAsync
    {
        Task<IEnumerable<Ingredient>> FindAllAsync();
        Task<IEnumerable<Ingredient>> FindByMenuItemIdAsync(int menuItemId);
        Task<Ingredient?> FindByIdAsync(int id);

        Task<Ingredient> CreateAsync(int menuItemId, Ingredient ingredient);
        Task<bool> UpdateAsync(Ingredient ingredient);
        Task<bool> DeleteAsync(int id);

        Task ReplaceForMenuItemAsync(int menuItemId, IEnumerable<Ingredient> ingredients);
    }
}