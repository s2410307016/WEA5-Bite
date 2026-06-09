using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
    // Ingredients are usually loaded together with MenuItem.
    // This DAO is mainly useful for direct CRUD operations and tests.

    public class AdoIngredientDao(IConnectionFactory connectionFactory) : IIngredientDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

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

        private async Task<int> InsertIngredientAsync(
            DbConnection connection,
            DbTransaction transaction,
            int menuItemId,
            Ingredient ingredient)
        {
            const string sql = """
                insert into Ingredient (MenuItemId, Name)
                output inserted.Id
                values (@MenuItemId, @Name)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@Name", ingredient.Name)
            );
        }

        #endregion

        public async Task<IEnumerable<Ingredient>> FindAllAsync()
        {
            const string sql = """
                select Id, MenuItemId, Name
                from Ingredient
                """;

            return await template.QueryAsync(sql, MapIngredientToRow);
        }

        public async Task<IEnumerable<Ingredient>> FindByMenuItemIdAsync(int menuItemId)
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

        public async Task<Ingredient?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, MenuItemId, Name
                from Ingredient
                where Id = @Id
                """;

            return await template.QuerySingleAsync(
                sql,
                MapIngredientToRow,
                new QueryParameter("@Id", id)
            );
        }

        public async Task<Ingredient> CreateAsync(int menuItemId, Ingredient ingredient)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                ingredient.MenuItemId = menuItemId;

                ingredient.Id = await InsertIngredientAsync(
                    connection,
                    transaction,
                    menuItemId,
                    ingredient
                );

                await transaction.CommitAsync();

                return ingredient;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Ingredient ingredient)
        {
            const string sql = """
                update Ingredient
                set MenuItemId = @MenuItemId,
                    Name = @Name
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", ingredient.Id),
                new QueryParameter("@MenuItemId", ingredient.MenuItemId),
                new QueryParameter("@Name", ingredient.Name)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                delete from Ingredient
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }

        public async Task ReplaceForMenuItemAsync(int menuItemId, IEnumerable<Ingredient> ingredients)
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

                foreach (Ingredient ingredient in ingredients)
                {
                    ingredient.MenuItemId = menuItemId;

                    ingredient.Id = await InsertIngredientAsync(
                        connection,
                        transaction,
                        menuItemId,
                        ingredient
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