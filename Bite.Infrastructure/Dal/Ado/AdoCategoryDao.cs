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

        private async Task<int> InsertCategoryAsync(DbConnection connection, DbTransaction transaction, int restaurantId, Category category)
        {
            const string sql = """
                insert into Category (RestaurantId, Name)
                output inserted.Id
                values (@RestaurantId, @Name)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Name", category.Name)
            );
        }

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

        #endregion

        public async Task<IEnumerable<Category>> FindAllAsync()
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                """;

            return await template.QueryAsync(sql, MapCategoryToRow);
        }

        public async Task<Category?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                where Id = @Id
                """;

            return await template.QuerySingleAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@Id", id)
            );
        }

        public async Task<IEnumerable<Category>> FindByMenuItemIdAsync(int menuItemId)
        {
            const string sql = """
                select c.Id, c.RestaurantId, c.Name
                from Category c
                inner join MenuItemCategory mic on c.Id = mic.CategoryId
                where mic.MenuItemId = @MenuItemId
                """;

            return await template.QueryAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@MenuItemId", menuItemId)
            );
        }

        public async Task<IEnumerable<Category>> FindByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        public async Task<IEnumerable<Category>> FindByRestaurantIdAndMenuItemIdAsync(int restaurantId, int menuItemId)
        {
            const string sql = """
                select c.Id, c.RestaurantId, c.Name
                from Category c
                inner join MenuItemCategory mic on c.Id = mic.CategoryId
                where mic.MenuItemId = @MenuItemId
                  and c.RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@MenuItemId", menuItemId)
            );
        }

        public async Task<Category?> FindByRestaurantIdAndCategoryIdAsync(int restaurantId, int categoryId)
        {
            const string sql = """
                select Id, RestaurantId, Name
                from Category
                where Id = @CategoryId
                  and RestaurantId = @RestaurantId
                """;

            return await template.QuerySingleAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@CategoryId", categoryId)
            );
        }

        //public async Task<Category> CreateAsync(int restaurantId, Category category)
        //{
        //    const string sql = """
        //insert into Category (RestaurantId, Name)
        //output inserted.Id
        //values (@RestaurantId, @Name)
        //""";

        //    category.RestaurantId = restaurantId;

        //    category.Id = await template.ExecuteScalarAsync<int>(
        //        sql,
        //        new QueryParameter("@RestaurantId", restaurantId),
        //        new QueryParameter("@Name", category.Name)
        //    );

        //    return category;
        //}

        public async Task<Category> CreateAsync(int restaurantId, Category category)
        {
            const string sql = """
                insert into Category (RestaurantId, Name)
                output inserted.Id
                values (@RestaurantId, @Name)
                """;

            category.RestaurantId = restaurantId;

            category.Id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Name", category.Name)
            );

            return category;
        }

        public async Task<bool> AddToMenuItemAsync(int menuItemId, int categoryId)
        {
            const string sql = """
                insert into MenuItemCategory (MenuItemId, CategoryId)
                values (@MenuItemId, @CategoryId)
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@CategoryId", categoryId)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> RemoveFromMenuItemAsync(int menuItemId, int categoryId)
        {
            const string sql = """
                delete from MenuItemCategory
                where MenuItemId = @MenuItemId
                  and CategoryId = @CategoryId
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@CategoryId", categoryId)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> ReplaceForMenuItemAsync(int menuItemId, IEnumerable<int> categoryIds)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                await template.ExecuteAsync(
                    connection,
                    transaction,
                    """
                    delete from MenuItemCategory
                    where MenuItemId = @MenuItemId
                    """,
                    new QueryParameter("@MenuItemId", menuItemId)
                );

                foreach (int categoryId in categoryIds.Distinct())
                {
                    await InsertMenuItemCategoryAsync(
                        connection,
                        transaction,
                        menuItemId,
                        categoryId
                    );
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

        public async Task<bool> UpdateAsync(Category category)
        {
            const string sql = """
                update Category
                set Name = @Name
                where Id = @Id
                  and RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", category.Id),
                new QueryParameter("@RestaurantId", category.RestaurantId),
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
                    delete from MenuItemCategory
                    where CategoryId = @CategoryId
                    """;

                await template.ExecuteAsync(connection,transaction, sql, new QueryParameter("@CategoryId", categoryId));

                const string sql2 = """
                    delete from Category
                    where Id = @CategoryId
                        and RestaurantId = @RestaurantId
                    """;

                int rowsAffected = await template.ExecuteAsync(connection, transaction, sql2,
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
    }
}