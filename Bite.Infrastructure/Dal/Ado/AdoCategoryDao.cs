using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoCategoryDao(IConnectionFactory connectionFactory) : ICategoryDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        private static Category MapCategoryToRow(IDataRecord row)
        {
            return new Category
            {
                Id = (int)row["Id"],
                Name = (string)row["Name"]
            };
        }

        public async Task<bool> AddToMenuItemAsync(int menuItemId, int categoryId) // creates connection between an existing menu and an existing category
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

        public async Task<Category> CreateAsync(int menuItemId, Category category) // creates category
        {
            const string sql = """
            insert into Category (Name)
            output inserted.Id
            values (@Name)
            """;

            int id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@Name", category.Name)
            );

            category.Id = id;
            return category;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
            delete from Category
            where Id = @Id
            """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<Category>> FindAllAsync()
        {
            const string sql = """
            select Id, Name from Category
            """;

            return await template.QueryAsync(sql, MapCategoryToRow);
        }

        public async Task<Category?> FindByIdAsync(int id)
        {
            const string sql = """
            select Id, Name from Category where Id = @Id
            """;

            return await template.QuerySingleAsync(sql, MapCategoryToRow, new QueryParameter("@Id", id));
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
        } // find all categorys from an MenuItem

        public async Task<bool> RemoveFromMenuItemAsync(int menuItemId, int categoryId) // remove Category from an MenuItem - not deleting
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

        public async Task<bool> ReplaceForMenuItemAsync(int menuItemId, IEnumerable<int> categoryIds) // delete all Categorys for a Menuitem and replace them with other categorys
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                const string deleteSql = """
                delete from MenuItemCategory
                where MenuItemId = @MenuItemId
                """;

                await template.ExecuteAsync(
                    connection,
                    transaction,
                    deleteSql,
                    new QueryParameter("@MenuItemId", menuItemId)
                );

                const string insertSql = """
                insert into MenuItemCategory (MenuItemId, CategoryId)
                values (@MenuItemId, @CategoryId)
                """;

                foreach (int categoryId in categoryIds)
                {
                    await template.ExecuteAsync(
                        connection,
                        transaction,
                        insertSql,
                        new QueryParameter("@MenuItemId", menuItemId),
                        new QueryParameter("@CategoryId", categoryId)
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
                new QueryParameter("@Name", category.Name),
                new QueryParameter("@Id", category.Id)
            );

            return rowsAffected > 0;
        }
    }
}
