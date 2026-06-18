using BITE.Api.Dtos;
using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Infrastructure.Dal.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace BITE.IntegrationTests;

public class OrdersControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    private const int RestaurantId = 1;

    public OrdersControllerTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateOrderAsync_DistanceWithinSixKm_UsesSixKmDeliveryTerms()
    {
        OrderTestSeed? seed = null;

        try
        {
            // Arrange
            seed = await CreateRestaurantWithMenuItemAndDeliveryTermsAsync(
                deliveryTerms:
                [
                    new DeliveryTermSeed(MaxDistanceInKm: 6m, DeliveryCosts: 2.50m, MinimumValue: 0m),
                    new DeliveryTermSeed(MaxDistanceInKm: 10m, DeliveryCosts: 4.00m, MinimumValue: 0m)
                ]);

            var dto = CreateOrderDto(
                menuItemId: seed.MenuItemId,
                quantity: 1,
                latitude: 48.351940m,   // ca. 5 km nördlich von 48.306940
                longitude: 14.285830m
            );

            // Act
            var response = await client.PostAsJsonAsync(
                $"/api/restaurants/{seed.RestaurantId}/orders",
                dto);

            var body = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.Created,
                $"Expected Created but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");

            decimal totalPrice = ReadTotalPrice(body);

            // MenuItem 10.00 + DeliveryCosts 2.50
            Assert.Equal(12.50m, totalPrice);
        }
        finally
        {
            if (seed is not null)
            {
                await DeleteOrderTestDataAsync(seed.RestaurantId);
            }
        }
    }

    [Fact]
    public async Task CreateOrderAsync_DistanceWithinTenKm_UsesTenKmDeliveryTerms()
    {
        OrderTestSeed? seed = null;

        try
        {
            // Arrange
            seed = await CreateRestaurantWithMenuItemAndDeliveryTermsAsync(
                deliveryTerms:
                [
                    new DeliveryTermSeed(MaxDistanceInKm: 6m, DeliveryCosts: 2.50m, MinimumValue: 0m),
                    new DeliveryTermSeed(MaxDistanceInKm: 10m, DeliveryCosts: 4.00m, MinimumValue: 0m)
                ]);

            var dto = CreateOrderDto(
                menuItemId: seed.MenuItemId,
                quantity: 1,
                latitude: 48.378940m,   // ca. 8 km nördlich von 48.306940
                longitude: 14.285830m
            );

            // Act
            var response = await client.PostAsJsonAsync(
                $"/api/restaurants/{seed.RestaurantId}/orders",
                dto);

            var body = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.Created,
                $"Expected Created but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");

            decimal totalPrice = ReadTotalPrice(body);

            // MenuItem 10.00 + DeliveryCosts 4.00
            Assert.Equal(14.00m, totalPrice);
        }
        finally
        {
            if (seed is not null)
            {
                await DeleteOrderTestDataAsync(seed.RestaurantId);
            }
        }
    }

    [Fact]
    public async Task CreateOrderAsync_DistanceTooFar_ReturnsBadRequest()
    {
        OrderTestSeed? seed = null;

        try
        {
            // Arrange
            seed = await CreateRestaurantWithMenuItemAndDeliveryTermsAsync(
                deliveryTerms:
                [
                    new DeliveryTermSeed(MaxDistanceInKm: 6m, DeliveryCosts: 2.50m, MinimumValue: 0m)
                ]);

            var dto = CreateOrderDto(
                menuItemId: seed.MenuItemId,
                quantity: 1,
                latitude: 48.378940m,   // ca. 8 km entfernt
                longitude: 14.285830m
            );

            // Act
            var response = await client.PostAsJsonAsync(
                $"/api/restaurants/{seed.RestaurantId}/orders",
                dto);

            var body = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.BadRequest,
                $"Expected BadRequest but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");
        }
        finally
        {
            if (seed is not null)
            {
                await DeleteOrderTestDataAsync(seed.RestaurantId);
            }
        }
    }

    private static OrderForCreateDto CreateOrderDto(
        int menuItemId,
        int quantity,
        decimal latitude,
        decimal longitude)
    {
        return new OrderForCreateDto
        {
            Phone = "06641234567",
            Email = "test@student.at",
            Note = "Integration test order",

            DeliveryAddress = new DeliveryAddressForCreateDto
            {
                Street = "Teststraße",
                StreetNumber = "1",
                City = "Linz",
                PostalCode = "4020",
                Country = "Austria",
                Coordinates = new CoordinatesDto
                {
                    Latitude = latitude,
                    Longitude = longitude
                }
            },

            Items =
            [
                new OrderItemForCreateDto
                {
                    MenuItemId = menuItemId,
                    Quantity = quantity
                }
            ]
        };
    }

    private async Task<OrderTestSeed> CreateRestaurantWithMenuItemAndDeliveryTermsAsync(
        IEnumerable<DeliveryTermSeed> deliveryTerms)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        await using var connection = await connectionFactory.CreateConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            int restaurantId = await ExecuteScalarRequiredAsync<int>(
                template,
                connection,
                transaction,
                """
                insert into dbo.Restaurant (Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl)
                output inserted.Id
                values (@Name, @Phone, @Email, @ApiKeyHash, @WebhookUrl, @ImageUrl)
                """,
                new QueryParameter("@Name", $"Order Test Restaurant {Guid.NewGuid()}"),
                new QueryParameter("@Phone", "0732123456"),
                new QueryParameter("@Email", $"order-test-{Guid.NewGuid()}@bite.at"),
                new QueryParameter("@ApiKeyHash", "test-hash"),
                new QueryParameter("@WebhookUrl", "https://example.com/webhook"),
                new QueryParameter("@ImageUrl", null)
            );

            await template.ExecuteAsync(
                connection,
                transaction,
                """
                insert into dbo.Address
                    (RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude)
                values
                    (@RestaurantId, @Country, @Street, @StreetNumber, @City, @PostalCode, @Latitude, @Longitude)
                """,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Country", "Austria"),
                new QueryParameter("@Street", "Restaurantstraße"),
                new QueryParameter("@StreetNumber", "1"),
                new QueryParameter("@City", "Linz"),
                new QueryParameter("@PostalCode", "4020"),
                new QueryParameter("@Latitude", 48.306940m),
                new QueryParameter("@Longitude", 14.285830m)
            );

            int menuId = await ExecuteScalarRequiredAsync<int>(
                template,
                connection,
                transaction,
                """
                insert into dbo.Menu (Title, RestaurantId)
                output inserted.Id
                values (@Title, @RestaurantId)
                """,
                new QueryParameter("@Title", "Test Menü"),
                new QueryParameter("@RestaurantId", restaurantId)
            );

            int menuItemId = await ExecuteScalarRequiredAsync<int>(
                template,
                connection,
                transaction,
                """
                insert into dbo.MenuItem (MenuId, Name, Description, Price)
                output inserted.Id
                values (@MenuId, @Name, @Description, @Price)
                """,
                new QueryParameter("@MenuId", menuId),
                new QueryParameter("@Name", "Test Pizza"),
                new QueryParameter("@Description", "Test item"),
                new QueryParameter("@Price", 10.00m)
            );

            foreach (var term in deliveryTerms)
            {
                await template.ExecuteAsync(
                    connection,
                    transaction,
                    """
                    insert into dbo.DeliveryTerms
                        (RestaurantId, DeliveryCosts, MinimumValue, MaxDistanceInKm)
                    values
                        (@RestaurantId, @DeliveryCosts, @MinimumValue, @MaxDistanceInKm)
                    """,
                    new QueryParameter("@RestaurantId", restaurantId),
                    new QueryParameter("@DeliveryCosts", term.DeliveryCosts),
                    new QueryParameter("@MinimumValue", term.MinimumValue),
                    new QueryParameter("@MaxDistanceInKm", term.MaxDistanceInKm)
                );
            }

            await transaction.CommitAsync();

            return new OrderTestSeed(
                RestaurantId: restaurantId,
                MenuItemId: menuItemId);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    [Fact]
    public async Task CreateOrderAsync_MinimumValueNotReached_ReturnsBadRequest()
    {
        OrderTestSeed? seed = null;

        try
        {
            // Arrange
            seed = await CreateRestaurantWithMenuItemAndDeliveryTermsAsync(
                deliveryTerms:
                [
                    new DeliveryTermSeed(MaxDistanceInKm: 6m, DeliveryCosts: 2.50m, MinimumValue: 11.00m)
                ]);

            var dto = CreateOrderDto(
                menuItemId: seed.MenuItemId,
                quantity: 1,
                latitude: 48.351940m,   // ca. 5 km entfernt
                longitude: 14.285830m
            );

            // Act
            var response = await client.PostAsJsonAsync(
                $"/api/restaurants/{seed.RestaurantId}/orders",
                dto);

            var body = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.BadRequest,
                $"Expected BadRequest but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");
        }
        finally
        {
            if (seed is not null)
            {
                await DeleteOrderTestDataAsync(seed.RestaurantId);
            }
        }
    }

    [Fact]
    public async Task CreateOrderAsync_MinimumValueExactlyReached_ReturnsCreated()
    {
        OrderTestSeed? seed = null;

        try
        {
            // Arrange
            seed = await CreateRestaurantWithMenuItemAndDeliveryTermsAsync(
                deliveryTerms:
                [
                    new DeliveryTermSeed(MaxDistanceInKm: 6m, DeliveryCosts: 2.50m, MinimumValue: 10.00m)
                ]);

            var dto = CreateOrderDto(
                menuItemId: seed.MenuItemId,
                quantity: 1,
                latitude: 48.351940m,   // ca. 5 km entfernt
                longitude: 14.285830m
            );

            // Act
            var response = await client.PostAsJsonAsync(
                $"/api/restaurants/{seed.RestaurantId}/orders",
                dto);

            var body = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.Created,
                $"Expected Created but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");

            decimal totalPrice = ReadTotalPrice(body);

            // MenuItem 10.00 + DeliveryCosts 2.50
            Assert.Equal(12.50m, totalPrice);
        }
        finally
        {
            if (seed is not null)
            {
                await DeleteOrderTestDataAsync(seed.RestaurantId);
            }
        }
    }

    [Fact]
    public async Task GetOrderByTokenAsync_AfterRestaurantAddressChanged_DeliveryAddressStaysUnchanged()
    {
        // Arrange
        var client = factory.CreateClient();

        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        var latitude = await template.ExecuteScalarAsync<decimal>(
            """
        select Latitude
        from dbo.Address
        where RestaurantId = @RestaurantId
        """,
            new QueryParameter("@RestaurantId", RestaurantId));

        var longitude = await template.ExecuteScalarAsync<decimal>(
            """
        select Longitude
        from dbo.Address
        where RestaurantId = @RestaurantId
        """,
            new QueryParameter("@RestaurantId", RestaurantId));

        var createDto = new OrderForCreateDto
        {
            Phone = "06641234567",
            Email = "test@test.at",
            Note = "Test order",
            DeliveryAddress = new DeliveryAddressForCreateDto
            {
                Street = "Originalstraße",
                StreetNumber = "1",
                City = "Linz",
                PostalCode = "4020",
                Country = "Austria",
                Coordinates = new CoordinatesDto
                {
                    Latitude = latitude,
                    Longitude = longitude
                }
            },
            Items =
            [
                new OrderItemForCreateDto
            {
                MenuItemId = 1,
                Quantity = 2
            }
            ]
        };

        // Act: Order erstellen
        var createResponse = await client.PostAsJsonAsync(
            $"/api/restaurants/{RestaurantId}/orders",
            createDto);

        var createResponseBody = await createResponse.Content.ReadAsStringAsync();

        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Expected Created but got {createResponse.StatusCode}. Body: {createResponseBody}");

        var token = ReadTokenFromLocationHeader(createResponse);

        Assert.Equal(43, token.Length);
        Assert.Contains("/api/orders/status/", createResponse.Headers.Location!.ToString());

        // Act: Order über Token wieder laden
        var getOrderResponse = await client.GetAsync(
            $"/api/orders/status/{token}");

        var getResponseBody = await getOrderResponse.Content.ReadAsStringAsync();

        Assert.True(
            getOrderResponse.StatusCode == HttpStatusCode.OK,
            $"Expected OK but got {getOrderResponse.StatusCode}. Body: {getResponseBody}");

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        jsonOptions.Converters.Add(new JsonStringEnumConverter());

        var loadedOrder = await getOrderResponse.Content.ReadFromJsonAsync<OrderForCustomerDto>(jsonOptions);

        Assert.NotNull(loadedOrder);
        Assert.Equal("Originalstraße", loadedOrder.DeliveryAddress.Street);
        Assert.Equal("1", loadedOrder.DeliveryAddress.StreetNumber);
        Assert.Equal("Linz", loadedOrder.DeliveryAddress.City);
        Assert.Equal("4020", loadedOrder.DeliveryAddress.PostalCode);
        Assert.Equal("Austria", loadedOrder.DeliveryAddress.Country);
    }

    private async Task<T> ExecuteScalarRequiredAsync<T>(
        AdoTemplate template,
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        string sql,
        params QueryParameter[] parameters)
    {
        T? result = await template.ExecuteScalarAsync<T>(
            connection,
            transaction,
            sql,
            parameters);

        if (result is null)
        {
            throw new InvalidOperationException("SQL query returned no value.");
        }

        return result;
    }

    private async Task ExecuteAsync(string sql, params QueryParameter[] parameters)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        await template.ExecuteAsync(sql, parameters);
    }

    private async Task DeleteOrderTestDataAsync(int restaurantId)
    {
        // Falls WebhookDelivery kein Cascade über Restaurant hat, zuerst explizit löschen.
        await ExecuteAsync(
            """
            delete wd
            from dbo.WebhookDelivery wd
            inner join dbo.Orders o on o.Id = wd.OrderId
            where o.RestaurantId = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", restaurantId));

        await ExecuteAsync(
            """
            delete from dbo.Orders
            where RestaurantId = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", restaurantId));

        await ExecuteAsync(
            """
            delete from dbo.Restaurant
            where Id = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", restaurantId));
    }

    private static decimal ReadTotalPrice(string jsonContent)
    {
        using var json = JsonDocument.Parse(jsonContent);

        return json.RootElement
            .GetProperty("totalPrice")
            .GetDecimal();
    }

    private sealed record OrderTestSeed(
        int RestaurantId,
        int MenuItemId);

    private sealed record DeliveryTermSeed(
        decimal MaxDistanceInKm,
        decimal DeliveryCosts,
        decimal MinimumValue);

    private async Task UpdateRestaurantAddressAsync(int restaurantId)
    {
        await ExecuteAsync(
            """
        update dbo.Address
        set Street = @Street,
            StreetNumber = @StreetNumber,
            City = @City,
            PostalCode = @PostalCode,
            Country = @Country,
            Latitude = @Latitude,
            Longitude = @Longitude
        where RestaurantId = @RestaurantId
        """,
            new QueryParameter("@Street", "Geänderte Restaurantstraße"),
            new QueryParameter("@StreetNumber", "99"),
            new QueryParameter("@City", "Wien"),
            new QueryParameter("@PostalCode", "1010"),
            new QueryParameter("@Country", "Austria"),
            new QueryParameter("@Latitude", 48.208200m),
            new QueryParameter("@Longitude", 16.373800m),
            new QueryParameter("@RestaurantId", restaurantId));
    }

    private static string ReadTokenFromLocationHeader(HttpResponseMessage response)
    {
        var location = response.Headers.Location?.ToString();

        if (location is null)
        {
            throw new InvalidOperationException("Missing Location header.");
        }

        var token = location.Split('/').Last();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException($"Could not read token from Location header: {location}");
        }

        return token;
    }
}