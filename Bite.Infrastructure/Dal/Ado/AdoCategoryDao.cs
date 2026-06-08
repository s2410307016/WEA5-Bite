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
                Name = (string)row["Name"]
            };
        }

        #endregion

        #region HelperFunctions

        private async Task<int> InsertCategoryAsync(
            DbConnection connection,
            DbTransaction transaction,
            Category category)
        {
            const string sql = """
                insert into Category (Name)
                output inserted.Id
                values (@Name)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@Name", category.Name)
            );
        }

        private async Task InsertMenuItemCategoryAsync(
            DbConnection connection,
            DbTransaction transaction,
            int menuItemId,
            int categoryId)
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
                select Id, Name
                from Category
                """;

            return await template.QueryAsync(sql, MapCategoryToRow);
        }

        public async Task<Category?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, Name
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
                select c.Id, c.Name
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

        public async Task<Category> CreateAsync(int menuItemId, Category category)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                // Creates a new category and directly connects it with the given MenuItem.
                category.Id = await InsertCategoryAsync(
                    connection,
                    transaction,
                    category
                );

                await InsertMenuItemCategoryAsync(
                    connection,
                    transaction,
                    menuItemId,
                    category.Id
                );

                await transaction.CommitAsync();

                return category;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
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
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", category.Id),
                new QueryParameter("@Name", category.Name)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                // CategoryId in MenuItemCategory has no ON DELETE CASCADE.
                // Therefore we first remove all relations and then delete the category itself.
                await template.ExecuteAsync(
                    connection,
                    transaction,
                    """
                    delete from MenuItemCategory
                    where CategoryId = @CategoryId
                    """,
                    new QueryParameter("@CategoryId", id)
                );

                int rowsAffected = await template.ExecuteAsync(
                    connection,
                    transaction,
                    """
                    delete from Category
                    where Id = @Id
                    """,
                    new QueryParameter("@Id", id)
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