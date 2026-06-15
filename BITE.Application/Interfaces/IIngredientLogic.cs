using BITE.Application.Results;
using BITE.Core.Entities;

namespace BITE.Application.Interfaces
{
    public interface IIngredientLogic
    {
        Task<IEnumerable<Ingredient>> GetAllIngredientsAsync(int restaurantId, int menuId, int menuItemId);
        Task<LogicResultGeneric<Ingredient>> GetIngredientById(int restaurantId, int menuId, int menuItemId, int ingredientId);

        Task<LogicResultGeneric<Ingredient>> CreateIngredientAsync(int restaurantId, int menuId, int menuItemId, Ingredient ingredient);

        Task<LogicResult> UpdateIngredientAsync(int restaurantId, int menuId, int menuItemId, int ingredientId, Ingredient ingredient);

        Task<LogicResult> DeleteIngredientAsync(int restaurantId, int menuId, int menuItemId, int ingredientId);
    }
}