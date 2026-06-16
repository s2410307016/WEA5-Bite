using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoMenuItemDao(IConnectionFactory connectionFactory) : IMenuItemDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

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

        private static Category MapCategoryToRow(IDataRecord row)
        {
            return new Category
            {
                Id = (int)row["Id"],
                Name = (string)row["Name"]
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

        #endregion

        #region HelperFunctions

        private async Task<int> InsertMenuItemAsync(
            DbConnection connection,
            DbTransaction transaction,
            int menuId,
            MenuItem menuItem)
        {
            const string sql = """
                insert into MenuItem (MenuId, Name, Description, Price)
                output inserted.Id
                values (@MenuId, @Name, @Description, @Price)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@Name", menuItem.Name),
                new QueryParameter("@Description", menuItem.Description),
                new QueryParameter("@Price", menuItem.Price)
            );
        }

        private async Task InsertCategoryRelationAsync(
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

        private async Task InsertIngredientAsync(
            DbConnection connection,
            DbTransaction transaction,
            int menuItemId,
            Ingredient ingredient)
        {
            const string sql = """
                insert into Ingredient (MenuItemId, Name)
                values (@MenuItemId, @Name)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@Name", ingredient.Name)
            );
        }

        private async Task InsertIngredientAsync(
            DbConnection connection,
            DbTransaction transaction,
            int menuItemId,
            string ingredientName)
        {
            const string sql = """
                insert into Ingredient (MenuItemId, Name)
                values (@MenuItemId, @Name)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@Name", ingredientName)
            );
        }

        private async Task<IEnumerable<Category>> FindCategoriesByMenuItemIdAsync(int menuItemId)
        {
            const string sql = """
                select c.Id, c.Name
                from Category c
                inner join MenuItemCategory mic on mic.CategoryId = c.Id
                where mic.MenuItemId = @MenuItemId
                """;

            return await template.QueryAsync(
                sql,
                MapCategoryToRow,
                new QueryParameter("@MenuItemId", menuItemId)
            );
        }

        private async Task<IEnumerable<Ingredient>> FindIngredientsByMenuItemIdAsync(int menuItemId)
        {
            const string sql = """
                select Id, MenuItemId, Name
                from Ingredient
                where MenuItemId = @MenuItemId
                """;

            return await template.QueryAsync(
                sql,
                MapIngredientToRow,
                new QueryParameter("@MenuItemId", menuItemId)
            );
        }

        private async Task LoadChildDataAsync(MenuItem menuItem)
        {
            menuItem.Categories = (await FindCategoriesByMenuItemIdAsync(menuItem.Id)).ToList();
            menuItem.Ingredients = (await FindIngredientsByMenuItemIdAsync(menuItem.Id)).ToList();
        }

        private async Task LoadChildDataAsync(IEnumerable<MenuItem> menuItems)
        {
            foreach (MenuItem menuItem in menuItems)
            {
                await LoadChildDataAsync(menuItem);
            }
        }

        #endregion

        public async Task<IEnumerable<MenuItem>> FindAllAsync()
        {
            const string sql = """
                select Id, MenuId, Name, Description, Price
                from MenuItem
                """;

            List<MenuItem> menuItems = (await template.QueryAsync(sql, MapMenuItemToRow)).ToList();

            await LoadChildDataAsync(menuItems);

            return menuItems;
        }

        public async Task<IEnumerable<MenuItem>> FindByMenuIdAsync(int menuId)
        {
            const string sql = """
                select Id, MenuId, Name, Description, Price
                from MenuItem
                where MenuId = @MenuId
                """;

            List<MenuItem> menuItems = (await template.QueryAsync(
                sql,
                MapMenuItemToRow,
                new QueryParameter("@MenuId", menuId)
            )).ToList();

            await LoadChildDataAsync(menuItems);

            return menuItems;
        }

        public async Task<MenuItem?> FindByIdAsync(int restaurantId, int menuItemId)
        {
            const string sql = """
                select mi.Id, mi.MenuId, mi.Name, mi.Description, mi.Price
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where m.RestaurantId = @RestaurantId
                and Id = @Id
                """;

            MenuItem? menuItem = await template.QuerySingleAsync(
                sql,
                MapMenuItemToRow,
                new QueryParameter("@Id", menuItemId),
                new QueryParameter("@RestaurantId", restaurantId));

            if (menuItem is null)
            {
                return null;
            }

            await LoadChildDataAsync(menuItem);

            return menuItem;
        }

        public async Task<List<MenuItem>> FindByIdsAsync(int restaurantId, IEnumerable<int> ids)
        {
            List<MenuItem> result = [];

            const string sql = """
                select mi.Id, mi.MenuId, mi.Name, mi.Description, mi.Price
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where m.RestaurantId = @RestaurantId
                and mi.Id = @Id
                """;

            foreach (int id in ids)
            {
                MenuItem? menuItem = await template.QuerySingleAsync(
                    sql,
                    MapMenuItemToRow,
                    new QueryParameter("@Id", id),
                    new QueryParameter("@RestaurantId", restaurantId));
                
                if (menuItem is not null)
                {
                    result.Add(menuItem);
                }
            }
            return result;
        }

        public async Task<MenuItem> CreateAsync(int menuId, MenuItem menuItem)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                menuItem.MenuId = menuId;

                menuItem.Id = await InsertMenuItemAsync(
                    connection,
                    transaction,
                    menuId,
                    menuItem
                );

                foreach (Category category in menuItem.Categories)
                {
                    await InsertCategoryRelationAsync(
                        connection,
                        transaction,
                        menuItem.Id,
                        category.Id
                    );
                }

                foreach (Ingredient ingredient in menuItem.Ingredients)
                {
                    await InsertIngredientAsync(
                        connection,
                        transaction,
                        menuItem.Id,
                        ingredient
                    );

                    ingredient.MenuItemId = menuItem.Id;
                }

                await transaction.CommitAsync();

                return menuItem;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(MenuItem menuItem)
        {
            const string sql = """
                update MenuItem
                set MenuId = @MenuId,
                    Name = @Name,
                    Description = @Description,
                    Price = @Price
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", menuItem.Id),
                new QueryParameter("@MenuId", menuItem.MenuId),
                new QueryParameter("@Name", menuItem.Name),
                new QueryParameter("@Description", menuItem.Description),
                new QueryParameter("@Price", menuItem.Price)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                delete from MenuItem
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }

        public async Task ReplaceCategoriesAsync(int menuItemId, IEnumerable<int> categoryIds)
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
                    await InsertCategoryRelationAsync(
                        connection,
                        transaction,
                        menuItemId,
                        categoryId
                    );
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ReplaceIngredientsAsync(int menuItemId, IEnumerable<string> ingredientNames)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                await template.ExecuteAsync(
                    connection,
                    transaction,
                    """
                    delete from Ingredient
                    where MenuItemId = @MenuItemId
                    """,
                    new QueryParameter("@MenuItemId", menuItemId)
                );

                foreach (string ingredientName in ingredientNames
                             .Where(name => !string.IsNullOrWhiteSpace(name))
                             .Select(name => name.Trim())
                             .Distinct())
                {
                    await InsertIngredientAsync(
                        connection,
                        transaction,
                        menuItemId,
                        ingredientName
                    );
                }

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