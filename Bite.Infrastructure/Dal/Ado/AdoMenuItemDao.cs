using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;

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
                RestaurantId = (int)row["RestaurantId"],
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

        #region ChildData

        private async Task<IEnumerable<Category>> FindCategoriesByMenuItemIdAsync(int menuItemId)
        {
            const string sql = """
                select c.Id, c.RestaurantId, c.Name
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

            List<MenuItem> menuItems = (await template.QueryAsync(
                sql,
                MapMenuItemToRow
            )).ToList();

            await LoadChildDataAsync(menuItems);

            return menuItems;
        }

        public async Task<IEnumerable<MenuItem>> FindByMenuIdAsync(int restaurantId, int menuId)
        {
            const string sql = """
                select mi.Id, mi.MenuId, mi.Name, mi.Description, mi.Price
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where mi.MenuId = @MenuId
                and m.RestaurantId = @RestaurantId
                """;

            List<MenuItem> menuItems = (await template.QueryAsync(
                sql,
                MapMenuItemToRow,
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@RestaurantId", restaurantId)
            )).ToList();

            await LoadChildDataAsync(menuItems);

            return menuItems;
        }

        public async Task<MenuItem?> FindByIdAsync(
            int restaurantId,
            int menuId,
            int menuItemId)
        {
            const string sql = """
                select mi.Id, mi.MenuId, mi.Name, mi.Description, mi.Price
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where mi.Id = @MenuItemId
                and mi.MenuId = @MenuId
                and m.RestaurantId = @RestaurantId
                """;

            MenuItem? menuItem = await template.QuerySingleAsync(
                sql,
                MapMenuItemToRow,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@RestaurantId", restaurantId)
            );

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
                and mi.Id = @MenuItemId
                """;

            foreach (int id in ids.Distinct())
            {
                MenuItem? menuItem = await template.QuerySingleAsync(
                    sql,
                    MapMenuItemToRow,
                    new QueryParameter("@MenuItemId", id),
                    new QueryParameter("@RestaurantId", restaurantId)
                );

                if (menuItem is not null)
                {
                    await LoadChildDataAsync(menuItem);
                    result.Add(menuItem);
                }
            }

            return result;
        }

        public async Task<MenuItem> CreateAsync(
            int restaurantId,
            int menuId,
            MenuItem menuItem)
        {
            const string sql = """
                insert into MenuItem (MenuId, Name, Description, Price)
                output inserted.Id
                values (@MenuId, @Name, @Description, @Price)
                """;

            menuItem.MenuId = menuId;

            int createdId = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@Name", menuItem.Name),
                new QueryParameter("@Description", menuItem.Description),
                new QueryParameter("@Price", menuItem.Price)
            );

            menuItem.Id = createdId;

            return menuItem;
        }

        public async Task<bool> UpdateAsync(
            int restaurantId,
            int menuId,
            int menuItemId,
            MenuItem menuItem)
        {
            const string sql = """
                update mi
                set mi.Name = @Name,
                    mi.Description = @Description,
                    mi.Price = @Price
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where mi.Id = @MenuItemId
                and mi.MenuId = @MenuId
                and m.RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Name", menuItem.Name),
                new QueryParameter("@Description", menuItem.Description),
                new QueryParameter("@Price", menuItem.Price)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(
            int restaurantId,
            int menuId,
            int menuItemId)
        {
            const string sql = """
                delete mi
                from MenuItem mi
                inner join Menu m on mi.MenuId = m.Id
                where mi.Id = @MenuItemId
                and mi.MenuId = @MenuId
                and m.RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@RestaurantId", restaurantId)
            );

            return rowsAffected > 0;
        }
    }
}