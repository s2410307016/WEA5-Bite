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
    public class AdoMenuDao(IConnectionFactory connectionFactory) : IMenuDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region "MapperFunctions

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

        #endregion

        #region HelperFunctions
        private static void AddParameter(DbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        private async Task<IEnumerable<MenuItem>> FindMenuItemsByMenuIdAsync(int menuId)
        {
            const string sql = """
                select id, MenuId, Name, Desciption, Price from MenuItem where MenuId = @MenuId
                """;

            return await template.QueryAsync(sql, MapMenuItemToRow, new QueryParameter("@MenuId", menuId));
        }

        private async Task<int> InsertMenuAsync(DbConnection connection, DbTransaction transaction, int restaurantId, Menu menu)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
                insert into Menu (RestaurantId, Title)
                output inserted.Id
                values (@RestaurantId, @Title)
                """;

            AddParameter(command, "@RestaurantId", restaurantId);
            AddParameter(command, "@Title", menu.Title);

            object? result = await command.ExecuteScalarAsync();

            return (int)result!;
        }

        private async Task<int> InsertMenuItemAsync(DbConnection connection, DbTransaction transaction, int menuId, MenuItem menuItem)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
                insert into MenuItem (MenuId, Name, Description, Price)
                output inserted.Id
                values (@MenuId, @Name, @Description, @Price)
                """;

            AddParameter(command, "@MenuId", menuId);
            AddParameter(command, "@Name", menuItem.Name);
            AddParameter(command, "@Description", menuItem.Description);
            AddParameter(command, "@Price", menuItem.Price);

            object? result = await command.ExecuteScalarAsync();

            return (int)result!;
        }
        #endregion

        public async Task<Menu> CreateAsync(int restaurantId, Menu menu)
        {
            const string sql = """
                insert into Menu (Title, RestaurantId)
                output inserted.Id
                values (@Title, @RestaurantId)
                """;

            object? result = await template.ExecuteScalarAsync(
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Title", menu.Title)
                );

            menu.Id = (int)result!;

            return menu;
        }

        public async Task<Menu> CreateWithItemsAsync(int restaurantId, Menu menu) // if we want to do it all in 1 request with transaction
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                menu.Id = await InsertMenuAsync(connection, transaction, restaurantId, menu);

                foreach (var item in menu.MenuItemList)
                {
                    item.MenuId = menu.Id;

                    item.Id = await InsertMenuItemAsync(
                        connection,
                        transaction,
                        menu.Id,
                        item
                    );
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

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "delete from Menu where Id = @Id";

            int rowsAffected = await template.ExecuteAsync(sql, new QueryParameter("@Id", id));

            return rowsAffected > 0;
        }

        public async Task<Menu?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, Title, RestaurantId from Menu where Id = @Id
                """;

            Menu? menu = await template.QuerySingleAsync(sql, MapMenuToRow, new QueryParameter("@Id", id));

            if (menu is null)
            {
                return null;
            }

            menu.MenuItemList = (await FindMenuItemsByMenuIdAsync(menu.Id)).ToList();

            return menu;
        }

        public async Task<IEnumerable<Menu>> FindByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, Title, RestaurantId from Menu where RestaurantId = @RestaurantId
                """;

            var menus = (await template.QueryAsync(sql, MapMenuToRow, new QueryParameter("@RestaurantId", restaurantId))).ToList();

            foreach (var menu in menus)
            {
                menu.MenuItemList = (await FindMenuItemsByMenuIdAsync(menu.Id)).ToList();
            }

            return menus;
        }

        public async Task<bool> ReplaceItemsAsync(int menuId, IEnumerable<MenuItem> items)
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await using (var deleteCommand = connection.CreateCommand())
                {
                    deleteCommand.Transaction = transaction;

                    deleteCommand.CommandText = """
                        delete from MenuItem
                        where MenuId = @MenuId
                        """;

                    AddParameter(deleteCommand, "@MenuId", menuId);

                    await deleteCommand.ExecuteNonQueryAsync();
                }

                foreach (var item in items)
                {
                    item.MenuId = menuId;

                    await InsertMenuItemAsync(
                        connection,
                        transaction,
                        menuId,
                        item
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

        public async Task<bool> UpdateAsync(Menu menu)
        {
            const string sql = """
                update Menu set Title = @Title where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(sql, new QueryParameter("@Id", menu.Id), new QueryParameter("@Title", menu.Title));

            return rowsAffected > 0;
        }
    }
}
