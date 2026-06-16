using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Transactions;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoMenuDao(IConnectionFactory connectionFactory) : IMenuDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        public async Task<bool> DeleteAsync(int restaurantId, int menuId)
        {
            const string sql = """
                delete from Menu
                where menuId = @menuId
                and restaurantId = @restaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(sql, new QueryParameter("@menuId", menuId),
                                                                new QueryParameter("@restaurantId", restaurantId));

            return rowsAffected > 0;
        }















        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------
        //-----------------------------------------------------------------------------------------


        #region MapperFunctions

        private static Menu MapMenuToRow(IDataRecord row)
        {
            return new Menu
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],
                Title = (string)row["Title"],
                MenuItemList = []
            };
        }

        private static MenuItem MapMenuItemToRow(IDataRecord row)
        {
            return new MenuItem
            {
                Id = (int)row["Id"],
                MenuId = (int)row["MenuId"],
                Name = (string)row["Name"],
                Description = row["Description"] as string,
                Price = (decimal)row["Price"],
                Ingredients = [],
                Categories = []
            };
        }

        private static Ingredient MapIngredientToRow(IDataRecord row)
        {
            return new Ingredient
            {
                Id = (int)row["Id"],
                MenuItemId = (int)row["MenuItemId"],
                Name = (string)row["Name"]
            };
        }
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

        private async Task<IEnumerable<MenuItem>> FindMenuItemsByMenuIdWithTransactionAsync(
            DbConnection connection, DbTransaction transaction, int menuId)
        {
            const string sql = """
                select id, MenuId, Name, Description, Price
                from MenuItem
                where MenuId = @MenuId
                """;

            return await template.QueryAsync(
                connection,
                transaction,
                sql,
                MapMenuItemToRow,
                new QueryParameter("@MenuId", menuId));
        }

        private async Task<IEnumerable<Ingredient>> FindIngredientsByMenuItemIdWithTransactionAsync(
            DbConnection connection, DbTransaction transaction, int menuItemId)
        {
            const string sql = """
                select Id, MenuItemId, Name
                from Ingredient
                where MenuItemId = @MenuItemId
                """;

            return await template.QueryAsync(
                connection,
                transaction,
                sql,
                MapIngredientToRow,
                new QueryParameter("@MenuItemId", menuItemId));
        }

        private async Task<IEnumerable<Category>> FindCategoriesByMenuItemIdWithTransactionAsync(
            DbConnection connection, DbTransaction transaction, int restaurantId, int menuId, int menuItemId)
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

            return await template.QueryAsync(
                connection,
                transaction,
                sql,
                MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@MenuItemId", menuItemId));
        }


        private Task<int> InsertMenuAsync(DbConnection connection,
                                          DbTransaction transaction,
                                          int restaurantId,
                                          Menu menu)
        {
            const string sql = """
                insert into Menu (RestaurantId, Title)
                output inserted.Id
                values (@RestaurantId, @Title)
                """;

            return template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Title", menu.Title));
        }

        private Task<int> InsertMenuItemAsync(DbConnection connection,
                                              DbTransaction transaction,
                                              int menuId,
                                              MenuItem menuItem)
        {
            const string sql = """
                insert into MenuItem (MenuId, Name, Description, Price)
                output inserted.Id
                values (@MenuId, @Name, @Description, @Price)
                """;

            return template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@Name", menuItem.Name),
                new QueryParameter("@Description", menuItem.Description),
                new QueryParameter("@Price", menuItem.Price));
        }

        private async Task<int> InsertIngredientAsync(DbConnection connection,
                                                     DbTransaction transaction,
                                                     int menuItemId,
                                                     Ingredient ingredient)
        {
            const string sql = """
                insert into Ingredient (MenuItemId, Name)
                output inserted.Id
                values (@MenuItemId, @Name)
                """;

            return ingredient.Id = await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@Name", ingredient.Name));
        }

        private async Task<int> GetOrCreateCategoryAsync(DbConnection connection,
                                                        DbTransaction transaction,
                                                        int restaurantId,
                                                        Category category)
        {
            const string findSql = """
                select Id, RestaurantId, Name
                from Category
                where Name = @Name
                  and RestaurantId = @RestaurantId
                """;

            var existingCategory = await template.QuerySingleAsync(
                connection,
                transaction,
                findSql,
                MapCategoryToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Name", category.Name)
            );

            if (existingCategory is not null)
            {
                return existingCategory.Id;
            }

            const string createSql = """
                insert into Category (RestaurantId, Name)
                output inserted.Id
                values (@RestaurantId, @Name)
                """;

            category.RestaurantId = restaurantId;

            category.Id = await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                createSql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Name", category.Name)
            );

            return category.Id;
        }

        private async Task InsertCategoryAsync(DbConnection connection,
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

        private async Task<bool> UpdateTitleWithTransactionAsync(DbConnection connection,
                                                                 DbTransaction transaction,
                                                                 int restaurantId,
                                                                 int menuId,
                                                                 string title)
        {
            const string sql = """
                update Menu
                set Title = @Title
                where Id = @Id
                and RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@Id", menuId),
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Title", title));

            return rowsAffected > 0;
        }

        private async Task ReplaceItemsWithTransactionAsync(DbConnection connection,
                                                            DbTransaction transaction,
                                                            int restaurantId,
                                                            int menuId,
                                                            IEnumerable<MenuItem> items)
        {
            var sql = """
                delete from MenuItem
                where MenuId = @MenuId
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuId", menuId));

            foreach (var item in items)
            {
                item.MenuId = menuId;

                item.Id = await InsertMenuItemAsync(
                    connection,
                    transaction,
                    menuId,
                    item);

                foreach (var category in item.Categories)
                {
                    category.Id = await GetOrCreateCategoryAsync(
                        connection,
                        transaction,
                        restaurantId,
                        category);

                    await InsertCategoryAsync(
                        connection,
                        transaction,
                        item.Id,
                        category.Id);
                }

                foreach (var ingredient in item.Ingredients)
                {
                    ingredient.MenuItemId = item.Id;

                    ingredient.Id = await InsertIngredientAsync(
                        connection,
                        transaction,
                        item.Id,
                        ingredient);
                }
            }
        }

        #endregion

        public async Task<List<Menu>> FindByRestaurantIdAsync(int restaurantId)
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            const string sql = """
                select Id, Title, RestaurantId
                from Menu
                where RestaurantId = @RestaurantId
                """;

            var menus = (await template.QueryAsync(connection, transaction, sql, MapMenuToRow,
                                                   new QueryParameter("@RestaurantId", restaurantId))).ToList();
            foreach (var menu in menus)
            {
                menu.MenuItemList = (await FindMenuItemsByMenuIdWithTransactionAsync(connection, transaction, menu.Id)).ToList();

                foreach (var menuItem in menu.MenuItemList)
                {
                    menuItem.Ingredients = (await FindIngredientsByMenuItemIdWithTransactionAsync(connection, transaction, menuItem.Id)).ToList();
                    menuItem.Categories = (await FindCategoriesByMenuItemIdWithTransactionAsync(connection, transaction, restaurantId, menu.Id, menuItem.Id)).ToList();
                }
            }

            await transaction.CommitAsync();

            return menus;
        }

        public async Task<Menu?> FindByIdAsync(int restaurantId, int menuId)
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            const string sql = """
                select Id, Title, RestaurantId
                from Menu
                where Id = @Id
                and RestaurantId = @RestaurantId
                """;

            Menu? menu = await template.QuerySingleAsync(
                connection,
                transaction,
                sql,
                MapMenuToRow,
                new QueryParameter("@Id", menuId),
                new QueryParameter("@RestaurantId", restaurantId));

            if (menu is null)
            {
                return null;
            }

            menu.MenuItemList = (await FindMenuItemsByMenuIdWithTransactionAsync(connection, transaction, menu.Id)).ToList();

            foreach (var menuItem in menu.MenuItemList)
            {
                menuItem.Ingredients = (await FindIngredientsByMenuItemIdWithTransactionAsync(connection, transaction, menuItem.Id)).ToList();
                menuItem.Categories = (await FindCategoriesByMenuItemIdWithTransactionAsync(connection, transaction, restaurantId, menu.Id, menuItem.Id)).ToList();
            }
            await transaction.CommitAsync();

            return menu;
        }

        public async Task<Menu?> FindByTitleAsync(int restaurantId, string title)
        {

            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            const string sql = """
                select Id, Title, RestaurantId
                from Menu
                where Title = @Title
                and RestaurantId = @RestaurantId
                """;

            Menu? menu = await template.QuerySingleAsync(
                connection,
                transaction,
                sql,
                MapMenuToRow,
                new QueryParameter("@Title", title),
                new QueryParameter("@RestaurantId", restaurantId));

            if (menu is null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            menu.MenuItemList = (await FindMenuItemsByMenuIdWithTransactionAsync(connection, transaction, menu.Id)).ToList();

            await transaction.CommitAsync();
            return menu;
        }

        public async Task CreateAsync(int restaurantId, Menu menu)
        {
            const string sql = """
                insert into Menu (Title, RestaurantId)
                output inserted.Id
                values (@Title, @RestaurantId)
                """;

            int id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Title", menu.Title)
                );

            menu.Id = id;
        }

        public async Task<Menu> CreateWithItemsAsync(int restaurantId, Menu menu)
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                menu.Id = await InsertMenuAsync(connection, transaction, restaurantId, menu);

                foreach (var item in menu.MenuItemList)
                {
                    item.MenuId = menu.Id;
                    item.Id = await InsertMenuItemAsync(connection, transaction, menu.Id, item);

                    foreach (var category in item.Categories)
                    {
                        category.Id = await GetOrCreateCategoryAsync(connection, transaction, restaurantId, category);

                        await InsertCategoryAsync(connection, transaction, item.Id, category.Id);
                    }

                    foreach (var ingredient in item.Ingredients)
                    {
                        ingredient.Id = await InsertIngredientAsync(connection, transaction, item.Id, ingredient);
                    }
                }

                await transaction.CommitAsync();

                return menu;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateTitleAsync(int restaurantId, int menuId, string title)
        {
            const string sql = """
                update Menu
                set Title = @Title
                where Id = @Id
                and RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", menuId),
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Title", title));

            return rowsAffected > 0;
        }

        public async Task<bool> UpdateAsync(int restaurantId,
                                            int menuId,
                                            string title,
                                            IEnumerable<MenuItem> items)
        {
            var itemList = items.ToList();

            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                bool titleUpdated = await UpdateTitleWithTransactionAsync(
                    connection,
                    transaction,
                    restaurantId,
                    menuId,
                    title);

                if (!titleUpdated)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                await ReplaceItemsWithTransactionAsync(
                    connection,
                    transaction,
                    restaurantId,
                    menuId,
                    itemList);

                await transaction.CommitAsync();
                return true;

            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ReplaceItemsAsync(int restaurantId, int menuId, IEnumerable<MenuItem> items)
        {
            var itemList = items.ToList();

            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await ReplaceItemsWithTransactionAsync(
                    connection,
                    transaction,
                    restaurantId,
                    menuId,
                    items);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }




    }
}
