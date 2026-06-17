using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BITE.IntegrationTests;

public class CategoryCascadeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;

    private const int RestaurantId = 1;
    private const int MenuId = 1;

    public CategoryCascadeTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task CreateCategory_WithValidRestaurantId_ShouldCreateCategory()
    {
        // Arrange
        await using var scope = factory.Services.CreateAsyncScope();

        var categoryDao = scope.ServiceProvider.GetRequiredService<ICategoryDaoAsync>();
        var menuItemDao = scope.ServiceProvider.GetRequiredService<IMenuItemDaoAsync>();
        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        int? categoryId = null;

        var category = new Category
        {
            RestaurantId = RestaurantId,
            Name = $"Test Category {Guid.NewGuid()}"
        };

        try
        {
            // Act
            var created = await categoryDao.CreateAsync(RestaurantId, category);
            categoryId = created.Id;

            // Assert
            Assert.True(created.Id > 0);
            Assert.Equal(RestaurantId, created.RestaurantId);
            Assert.Equal(category.Name, created.Name);

            var loaded = await categoryDao.FindByIdAsync(created.Id);

            Assert.NotNull(loaded);
            Assert.Equal(created.Id, loaded.Id);
            Assert.Equal(RestaurantId, loaded.RestaurantId);
            Assert.Equal(category.Name, loaded.Name);

            var countInDatabase = await CountAsync(template,
                """
                select count(*)
                from dbo.Category
                where Id = @CategoryId
                  and RestaurantId = @RestaurantId
                  and Name = @Name
                """,
                new QueryParameter("@CategoryId", created.Id),
                new QueryParameter("@RestaurantId", RestaurantId),
                new QueryParameter("@Name", category.Name));

            Assert.Equal(1, countInDatabase);
        }
        finally
        {
            if (categoryId is not null)
            {
                await DeleteTestDataAsync(template, categoryId: categoryId);
            }
        }
    }

    [Fact]
    public async Task DeleteMenuItem_ShouldDeleteMenuItemCategoryConnections()
    {
        // Arrange
        await using var scope = factory.Services.CreateAsyncScope();

        var categoryDao = scope.ServiceProvider.GetRequiredService<ICategoryDaoAsync>();
        var menuItemDao = scope.ServiceProvider.GetRequiredService<IMenuItemDaoAsync>();
        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        int? categoryId = null;
        int? menuItemId = null;

        try
        {
            categoryId = await InsertCategoryAsync(template, $"Test Category {Guid.NewGuid()}");
            menuItemId = await InsertMenuItemAsync(template, $"Test MenuItem {Guid.NewGuid()}");

            await InsertMenuItemCategoryAsync(template, menuItemId.Value, categoryId.Value);

            var connectionCountBeforeDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.MenuItemCategory
                where MenuItemId = @MenuItemId
                  and CategoryId = @CategoryId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value),
                new QueryParameter("@CategoryId", categoryId.Value));

            Assert.Equal(1, connectionCountBeforeDelete);

            // Act
            var deleted = await menuItemDao.DeleteAsync(menuItemId.Value);

            // Assert
            Assert.True(deleted);

            var menuItemCountAfterDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.MenuItem
                where Id = @MenuItemId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value));

            var connectionCountAfterDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.MenuItemCategory
                where MenuItemId = @MenuItemId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value));

            var categoryCountAfterDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.Category
                where Id = @CategoryId
                """,
                new QueryParameter("@CategoryId", categoryId.Value));

            var brokenConnections = await CountBrokenMenuItemCategoryConnectionsAsync(template);

            Assert.Equal(0, menuItemCountAfterDelete);
            Assert.Equal(0, connectionCountAfterDelete);
            Assert.Equal(1, categoryCountAfterDelete);
            Assert.Equal(0, brokenConnections);
        }
        finally
        {
            await DeleteTestDataAsync(template, menuItemId: menuItemId, categoryId: categoryId);
        }
    }

    [Fact]
    public async Task DeleteCategory_ShouldDeleteOnlyConnectionsButKeepMenuItems()
    {
        // Arrange
        await using var scope = factory.Services.CreateAsyncScope();

        var categoryDao = scope.ServiceProvider.GetRequiredService<ICategoryDaoAsync>();
        var menuItemDao = scope.ServiceProvider.GetRequiredService<IMenuItemDaoAsync>();
        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        int? categoryId = null;
        int? menuItemId = null;

        try
        {
            categoryId = await InsertCategoryAsync(template, $"Test Category {Guid.NewGuid()}");
            menuItemId = await InsertMenuItemAsync(template, $"Test MenuItem {Guid.NewGuid()}");

            await InsertMenuItemCategoryAsync(template, menuItemId.Value, categoryId.Value);

            var connectionCountBeforeDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.MenuItemCategory
                where MenuItemId = @MenuItemId
                  and CategoryId = @CategoryId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value),
                new QueryParameter("@CategoryId", categoryId.Value));

            Assert.Equal(1, connectionCountBeforeDelete);

            // Act
            var deleted = await categoryDao.DeleteAsync(RestaurantId, categoryId.Value);

            // Assert
            Assert.True(deleted);

            var categoryCountAfterDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.Category
                where Id = @CategoryId
                """,
                new QueryParameter("@CategoryId", categoryId.Value));

            var menuItemCountAfterDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.MenuItem
                where Id = @MenuItemId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value));

            var connectionCountAfterDelete = await CountAsync(template,
                """
                select count(*)
                from dbo.MenuItemCategory
                where CategoryId = @CategoryId
                """,
                new QueryParameter("@CategoryId", categoryId.Value));

            var brokenConnections = await CountBrokenMenuItemCategoryConnectionsAsync(template);

            Assert.Equal(0, categoryCountAfterDelete);
            Assert.Equal(1, menuItemCountAfterDelete);
            Assert.Equal(0, connectionCountAfterDelete);
            Assert.Equal(0, brokenConnections);
        }
        finally
        {
            await DeleteTestDataAsync(template, menuItemId: menuItemId, categoryId: categoryId);
        }
    }

    private static async Task<int> InsertCategoryAsync(AdoTemplate template, string name)
    {
        int? id = await template.ExecuteScalarAsync<int>(
            """
        insert into dbo.Category (RestaurantId, Name)
        output inserted.Id
        values (@RestaurantId, @Name)
        """,
            new QueryParameter("@RestaurantId", RestaurantId),
            new QueryParameter("@Name", name));

        Assert.NotNull(id);

        return id.Value;
    }

    private async Task<int> InsertMenuItemAsync(AdoTemplate template, string name)
    {
        int? id = await template.ExecuteScalarAsync<int>(
            """
            insert into dbo.MenuItem (MenuId, Name, Description, Price)
            output inserted.Id
            values (@MenuId, @Name, @Description, @Price)
            """,
            new QueryParameter("@MenuId", MenuId),
            new QueryParameter("@Name", name),
            new QueryParameter("@Description", "Test Description"),
            new QueryParameter("@Price", 9.90m));

        Assert.NotNull(id);

        return id.Value;
    }

    private async Task InsertMenuItemCategoryAsync(AdoTemplate template, int menuItemId, int categoryId)
    {
        await template.ExecuteAsync(
            """
            insert into dbo.MenuItemCategory (MenuItemId, CategoryId)
            values (@MenuItemId, @CategoryId)
            """,
            new QueryParameter("@MenuItemId", menuItemId),
            new QueryParameter("@CategoryId", categoryId));
    }

    private async Task<int> CountBrokenMenuItemCategoryConnectionsAsync(AdoTemplate template)
    {
        return await CountAsync(template,
            """
            select count(*)
            from dbo.MenuItemCategory mic
            left join dbo.MenuItem mi on mi.Id = mic.MenuItemId
            left join dbo.Category c on c.Id = mic.CategoryId
            where mi.Id is null
               or c.Id is null
            """);
    }

    private async Task<int> CountAsync(AdoTemplate template, string sql, params QueryParameter[] parameters)
    {
        int? count = await template.ExecuteScalarAsync<int>(sql, parameters);

        return count ?? 0;
    }

    private async Task DeleteTestDataAsync(AdoTemplate template, int? menuItemId = null, int? categoryId = null)
    {
        if (menuItemId is not null)
        {
            await template.ExecuteAsync(
                """
                delete from dbo.MenuItemCategory
                where MenuItemId = @MenuItemId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value));
        }

        if (categoryId is not null)
        {
            await template.ExecuteAsync(
                """
                delete from dbo.MenuItemCategory
                where CategoryId = @CategoryId
                """,
                new QueryParameter("@CategoryId", categoryId.Value));
        }

        if (menuItemId is not null)
        {
            await template.ExecuteAsync(
                """
                delete from dbo.MenuItem
                where Id = @MenuItemId
                """,
                new QueryParameter("@MenuItemId", menuItemId.Value));
        }

        if (categoryId is not null)
        {
            await template.ExecuteAsync(
                """
                delete from dbo.Category
                where Id = @CategoryId
                """,
                new QueryParameter("@CategoryId", categoryId.Value));
        }
    }
}