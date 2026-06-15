using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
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

        public async Task<Ingredient?> FindByIdAsync(int menuItemId, int ingredientId)
        {
            const string sql = """
                select Id, MenuItemId, Name
                from Ingredient
                Where MenuItemId = @MenuItemId
                and Id = @Id
                """;

            return await template.QuerySingleAsync(sql,
                                             MapIngredientToRow,
                                             new QueryParameter("@MenuItemId", menuItemId),
                                             new QueryParameter("@Id", ingredientId));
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

        //public async Task<Ingredient?> FindByIdAsync(int id)
        //{
        //    const string sql = """
        //        select Id, MenuItemId, Name
        //        from Ingredient
        //        where Id = @Id
        //        """;

        //    return await template.QuerySingleAsync(
        //        sql,
        //        MapIngredientToRow,
        //        new QueryParameter("@Id", id)
        //    );
        //}

        public async Task<Ingredient> CreateAsync(int menuItemId, Ingredient ingredient)
        {
            const string sql = """
        insert into Ingredient (MenuItemId, Name)
        output inserted.Id
        values (@MenuItemId, @Name)
        """;

            ingredient.MenuItemId = menuItemId;

            ingredient.Id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@MenuItemId", menuItemId),
                new QueryParameter("@Name", ingredient.Name)
            );

            return ingredient;
        }

        public async Task<bool> UpdateAsync(Ingredient ingredient)
        {
            const string sql = """
                update Ingredient
                set Name = @Name
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", ingredient.Id),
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
    }
}