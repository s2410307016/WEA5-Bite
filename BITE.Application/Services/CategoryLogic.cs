using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services
{
    public class CategoryLogic(
        ICategoryDaoAsync categoryDao,
        IRestaurantDaoAsync restaurantDao) : ICategoryLogic
    {
        private readonly ICategoryDaoAsync categoryDao = categoryDao
            ?? throw new ArgumentNullException(nameof(categoryDao));

        private readonly IRestaurantDaoAsync restaurantDao = restaurantDao
            ?? throw new ArgumentNullException(nameof(restaurantDao));

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(int restaurantId)
        {
            return await categoryDao.FindByRestaurantIdAsync(restaurantId);
        }

        public async Task<LogicResultGeneric<Category>> CreateCategoryAsync(int restaurantId, Category category)
        {
            if (category is null)
            {
                return LogicResultGeneric<Category>.InvalidInput("Category must not be null.");
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return LogicResultGeneric<Category>.InvalidInput("Category name must not be empty.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<Category>.NotFound("Restaurant not found.");
            }

            IEnumerable<Category> existingCategories = await categoryDao.FindByRestaurantIdAsync(restaurantId);

            bool alreadyExists = existingCategories.Any(c => c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                return LogicResultGeneric<Category>.AlreadyExists("Category already exists.");
            }

            Category createdCategory = await categoryDao.CreateAsync(restaurantId, category);

            return LogicResultGeneric<Category>.Success(createdCategory);
        }

        public async Task<LogicResult> UpdateCategoryAsync(int restaurantId, int categoryId, Category category)
        {
            if (category is null)
            {
                return LogicResult.InvalidInput("Category must not be null.");
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                return LogicResult.InvalidInput("Category name must not be empty.");
            }

            var existingCategory = await categoryDao.FindByRestaurantIdAndCategoryIdAsync(restaurantId, categoryId);

            if (existingCategory is null)
            {
                return LogicResult.NotFound("Category not found.");
            }

            IEnumerable<Category> existingCategories = await categoryDao.FindByRestaurantIdAsync(restaurantId);

            bool nameAlreadyUsed = existingCategories.Any(c =>
                c.Id != categoryId &&
                c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase));

            if (nameAlreadyUsed)
            {
                return LogicResult.AlreadyExists("Category already exists.");
            }

            bool updated = await categoryDao.UpdateAsync(restaurantId, categoryId, category);

            if (!updated)
            {
                return LogicResult.NotFound("Category not found.");
            }

            return LogicResult.Success();
        }

        public async Task<LogicResult> DeleteCategoryAsync(int restaurantId, int categoryId)
        {
            var existingCategory = await categoryDao.FindByRestaurantIdAndCategoryIdAsync(restaurantId, categoryId);

            if (existingCategory is null)
            {
                return LogicResult.NotFound("Category not found.");
            }

            bool deleted = await categoryDao.DeleteAsync(restaurantId, categoryId);

            if (!deleted)
            {
                return LogicResult.NotFound("Category not found.");
            }

            return LogicResult.Success();
        }

        public async Task<IEnumerable<Category>> GetCategoriesForMenuItemAsync(int restaurantId, int menuId, int menuItemId)
        {
            return await categoryDao.FindByMenuItemIdAsync(restaurantId, menuId, menuItemId);
        }

        public async Task<LogicResult> ReplaceCategoriesForMenuItemAsync(int restaurantId, int menuId, int menuItemId, IEnumerable<int> categoryIds)
        {
            if (categoryIds is null)
            {
                return LogicResult.InvalidInput("Category ids must not be null.");
            }

            List<int> distinctCategoryIds = categoryIds
                .Distinct()
                .ToList();

            if (distinctCategoryIds.Any(id => id <= 0))
            {
                return LogicResult.InvalidInput("Category ids must be greater than 0.");
            }

            bool replaced = await categoryDao.ReplaceForMenuItemAsync(restaurantId, menuId, menuItemId, distinctCategoryIds);

            if (!replaced)
            {
                return LogicResult.NotFound("MenuItem or category not found.");
            }

            return LogicResult.Success();
        }

        public async Task<LogicResultGeneric<Category>> GetCategoryByIdAsync(int restaurantId, int categoryId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Category>.InvalidInput("Invalid restaurant ID.");
            }

            if (categoryId <= 0)
            {
                return LogicResultGeneric<Category>.InvalidInput("Invalid category ID.");
            }

            var category = await categoryDao.FindByRestaurantIdAndCategoryIdAsync(restaurantId, categoryId);

            if (category is null)
            {
                return LogicResultGeneric<Category>.NotFound("Category does not exist.");
            }

            return LogicResultGeneric<Category>.Success(category);
        }
    }
}