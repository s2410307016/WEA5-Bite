using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoCategoryDao(IConnectionFactory connectionFactory) : ICategoryDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

        private static Category MapCategoryToRow(IDataRecord row)
        {
            return new Category
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],
                Name = (string)row["Name"]
            };
        }

        #endregion

        #region HelperFunctions

        private async Task InsertMenuItemCategoryAsync(DbConnection connection, DbTransaction transaction, int menuItemId, int categoryId)
        {
            const string sql = """
                insert into MenuItemCategory (MenuItemId, CategoryId)
                values (@MenuItemId, @CategoryId)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@CategoryId", categoryId)
            );
        }

        private async Task<bool> MenuItemBelongsToRestaurantAsync(DbConnection connection, DbTransaction transaction, int restaurantId, int menuId, int menuItemId)
        {
            const string sql = """
                select count(*)
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where mi.Id = @MenuItemId
                  and m.Id = @MenuId
                  and m.RestaurantId = @RestaurantId
                """;

            int count = await template.ExecuteScalarAsync<int>(connection, transaction, sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@MenuItemId", menuItemId)
            );

            return count > 0;
        }

        private async Task<bool> CategoryBelongsToRestaurantAsync(DbConnection connection, DbTransaction transaction, int restaurantId, int categoryId)
        {
            const string sql = """
                select count(*)
                from Category
                where Id = @CategoryId
                  and RestaurantId = @RestaurantId
                """;

            int count = await template.ExecuteScalarAsync<int>(connection, transaction, sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@CategoryId", categoryId)
            );

            return count > 0;
        }

        private async Task<bool> CategoriesBelongToRestaurantAsync(DbConnection connection, DbTransaction transaction, int restaurantId, IEnumerable<int> categoryIds)
        {
            foreach (int categoryId in categoryIds.Distinct())
            {
                bool exists = await CategoryBelongsToRestaurantAsync(connection, transaction, restaurantId, categoryId);

                if (!exists)
                {
                    return false;
                }
            }

            return true;
        }

        private async Task DeleteMenuItemCategoriesAsync(DbConnection connection, DbTransaction transaction, int menuItemId)
        {
            const string sql = """
                delete from MenuItemCategory
                where MenuItemId = @MenuItemId
                """;

            await template.ExecuteAsync(connection, transaction, sql, new QueryParameter("@MenuItemId", menuItemId));
        }

        #endregion

        public async Task<IEnumerable<Category>> FindByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(sql, MapCategoryToRow, new QueryParameter("@RestaurantId", restaurantId));
        }

        public async Task<Category?> FindByRestaurantIdAndCategoryIdAsync(int restaurantId, int categoryId)
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                where Id = @CategoryId
                  and RestaurantId = @RestaurantId
                """;

            return await template.QuerySingleAsync(sql, MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@CategoryId", categoryId)
            );
        }

        public async Task<Category?> FindByIdAsync(int categoryId)
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                where Id = @CategoryId
                """;

            return await template.QuerySingleAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@CategoryId", categoryId)
            );
        }

        public async Task<Category> CreateAsync(int restaurantId, Category category)
        {
            const string sql = """
                insert into Category (RestaurantId, Name)
                output inserted.Id
                values (@RestaurantId, @Name)
                """;

            category.RestaurantId = restaurantId;

            category.Id = await template.ExecuteScalarAsync<int>(sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Name", category.Name)
            );

            return category;
        }

        public async Task<bool> UpdateAsync(int restaurantId, int categoryId, Category category)
        {
            const string sql = """
                update Category
                set Name = @Name
                where Id = @CategoryId
                  and RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@CategoryId", categoryId),
                new QueryParameter("@Name", category.Name)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int restaurantId, int categoryId)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                const string sql = """
                    delete mic
                    from MenuItemCategory mic
                    inner join Category c on mic.CategoryId = c.Id
                    where c.Id = @CategoryId
                      and c.RestaurantId = @RestaurantId
                    """;

                await template.ExecuteAsync(connection, transaction, sql, new QueryParameter("@RestaurantId", restaurantId), new QueryParameter("@CategoryId", categoryId));

                const string deleteSql = """
                    delete from Category
                    where Id = @CategoryId
                      and RestaurantId = @RestaurantId
                    """;

                int rowsAffected = await template.ExecuteAsync(connection, transaction, deleteSql,
                    new QueryParameter("@RestaurantId", restaurantId),
                    new QueryParameter("@CategoryId", categoryId)
                );

                await transaction.CommitAsync();

                return rowsAffected > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Category>> FindByMenuItemIdAsync(int restaurantId, int menuId, int menuItemId)
        {
            const string sql = """
                select c.Id, c.RestaurantId, c.Name
                from Category c
                inner join MenuItemCategory mic on c.Id = mic.CategoryId
                inner join MenuItem mi on mic.MenuItemId = mi.Id
                inner join Menu m on mi.MenuId = m.Id
                where c.RestaurantId = @RestaurantId
                  and m.RestaurantId = @RestaurantId
                  and m.Id = @MenuId
                  and mi.Id = @MenuItemId
                """;

            return await template.QueryAsync(sql, MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@MenuItemId", menuItemId)
            );
        }

        public async Task<bool> ReplaceForMenuItemAsync(int restaurantId, int menuId, int menuItemId, IEnumerable<int> categoryIds)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                List<int> distinctCategoryIds = categoryIds
                    .Distinct()
                    .ToList();

                bool menuItemExists = await MenuItemBelongsToRestaurantAsync(connection, transaction, restaurantId, menuId, menuItemId);

                if (!menuItemExists)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                bool categoriesAreValid = await CategoriesBelongToRestaurantAsync(connection, transaction, restaurantId, distinctCategoryIds);

                if (!categoriesAreValid)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                await DeleteMenuItemCategoriesAsync(connection, transaction, menuItemId);

                foreach (int categoryId in distinctCategoryIds)
                {
                    await InsertMenuItemCategoryAsync(connection, transaction, menuItemId, categoryId);
                }

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}