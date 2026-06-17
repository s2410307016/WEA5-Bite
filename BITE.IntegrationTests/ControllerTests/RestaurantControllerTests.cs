using System.Net;
using System.Net.Http.Json;
using BITE.Api.Dtos;
using BITE.Infrastructure.Dal.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;

namespace BITE.IntegrationTests;

public class RestaurantsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    public RestaurantsControllerTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAllRestaurants_ShouldReturnSeededRestaurants()
    {
        // Act
        var response = await client.GetAsync("/api/restaurants");
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Expected OK but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");

        var restaurants = await response.Content.ReadFromJsonAsync<List<RestaurantDto>>();

        Assert.NotNull(restaurants);

        Assert.Contains(restaurants, r => r.Name == "Pizzi Flitzi");
        Assert.Contains(restaurants, r => r.Name == "Hubers Salat");
        Assert.Contains(restaurants, r => r.Name == "Restaurant Max");
    }

    [Fact]
    public async Task GetRestaurantById_WithExistingId_ShouldReturnRestaurant()
    {
        // Act
        var response = await client.GetAsync("/api/restaurants/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var restaurant = await response.Content.ReadFromJsonAsync<RestaurantDto>();

        Assert.NotNull(restaurant);
        Assert.Equal(1, restaurant.Id);
        Assert.Equal("Pizzi Flitzi", restaurant.Name);
        Assert.Equal("pflitzi@test.at", restaurant.Email);
        Assert.NotNull(restaurant.Address);
        Assert.Equal("Enns", restaurant.Address.City);
    }

    [Fact]
    public async Task GetRestaurantById_WithInvalidId_ShouldReturnNotFound()
    {
        // Act
        var response = await client.GetAsync("/api/restaurants/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SearchRestaurants_WhenMaxDistanceChanges_ShouldIncludeOrExcludeRestaurant()
    {
        // Arrange
        const int restaurantId = 1;
        const string restaurantName = "Pizzi Flitzi";

        var originalDeliveryTerms = await GetDeliveryTermsForRestaurantAsync(restaurantId);
        Assert.NotEmpty(originalDeliveryTerms);

        var restaurantCoordinates = await GetRestaurantCoordinatesAsync(restaurantId);
        Assert.NotNull(restaurantCoordinates);

        var dto = new DeliveryAddressSnapshotForCreateDto
        {
            Street = "Teststraße",
            StreetNumber = "10",
            City = "Enns",
            PostalCode = "4470",
            Country = "Austria",
            Coordinates = new CoordinatesDto
            {
                // ca. 1,1 km vom Restaurant entfernt
                Latitude = restaurantCoordinates.Value.Latitude + 0.01m,
                Longitude = restaurantCoordinates.Value.Longitude
            }
        };

        try
        {
            // Act 1: Reichweite groß genug setzen
            await UpdateAllDeliveryTermsMaxDistanceAsync(restaurantId, 10m);

            var responseInsideRange = await client.PostAsJsonAsync("/api/restaurants/search", dto);

            // Assert 1
            Assert.Equal(HttpStatusCode.OK, responseInsideRange.StatusCode);

            var restaurantsInsideRange =
                await responseInsideRange.Content.ReadFromJsonAsync<List<RestaurantDto>>();

            Assert.NotNull(restaurantsInsideRange);
            Assert.Contains(restaurantsInsideRange, r => r.Name == restaurantName);


            // Act 2: Reichweite zu klein setzen
            await UpdateAllDeliveryTermsMaxDistanceAsync(restaurantId, 0.1m);

            var responseOutsideRange = await client.PostAsJsonAsync("/api/restaurants/search", dto);

            // Assert 2
            Assert.Equal(HttpStatusCode.OK, responseOutsideRange.StatusCode);

            var restaurantsOutsideRange =
                await responseOutsideRange.Content.ReadFromJsonAsync<List<RestaurantDto>>();

            Assert.NotNull(restaurantsOutsideRange);
            Assert.DoesNotContain(restaurantsOutsideRange, r => r.Name == restaurantName);
        }
        finally
        {
            foreach (var deliveryTerm in originalDeliveryTerms)
            {
                await UpdateDeliveryTermMaxDistanceAsync(
                    deliveryTerm.Id,
                    deliveryTerm.MaxDistanceInKm);
            }
        }
    }

    [Fact]
    public async Task SearchRestaurants_WithCoordinates_ShouldReturnNearbyRestaurants()
    {
        // Arrange
        var dto = new DeliveryAddressSnapshotForCreateDto
        {
            Street = "Teststraße",
            StreetNumber = "10",
            City = "Enns",
            PostalCode = "4470",
            Country = "Austria",
            Coordinates = new CoordinatesDto
            {
                Latitude = 69.420000m,
                Longitude = 67.670000m
            }
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/restaurants/search", dto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var restaurants = await response.Content.ReadFromJsonAsync<List<RestaurantDto>>();

        Assert.NotNull(restaurants);
        Assert.Contains(restaurants, r => r.Name == "Pizzi Flitzi");
    }

    [Fact]
    public async Task CreateRestaurant_WithValidData_ShouldReturnCreatedAndApiKey()
    {
        // Arrange
        int? createdRestaurantId = null;
        string email = $"test-{Guid.NewGuid()}@restaurant.at";

        var dto = new RestaurantForCreateDto
        {
            Name = $"Test Restaurant {Guid.NewGuid()}",
            Phone = "06601234567",
            Email = email,
            WebhookUrl = "https://webhook.site/test",
            ImageUrl = "https://example.com/image.jpg",
            Address = new AddressForCreateDto
            {
                Country = "Austria",
                Street = "Teststraße",
                StreetNumber = "1",
                City = "Linz",
                PostalCode = "4020",
                Coordinates = new CoordinatesDto
                {
                    Latitude = 48.3069m,
                    Longitude = 14.2858m
                }
            }
        };

        try
        {
            // Act
            var response = await client.PostAsJsonAsync("/api/restaurants", dto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<RestaurantCreatedDto>();

            Assert.NotNull(created);
            Assert.NotNull(created.Restaurant);
            Assert.False(string.IsNullOrWhiteSpace(created.ApiKey));

            createdRestaurantId = created.Restaurant.Id;

            Assert.True(created.Restaurant.Id > 0);
            Assert.Equal(dto.Name, created.Restaurant.Name);
            Assert.Equal(dto.Email, created.Restaurant.Email);

            var restaurantInDatabase = await CountAsync(
                """
                select count(*)
                from dbo.Restaurant
                where Id = @RestaurantId
                  and Email = @Email
                """,
                new QueryParameter("@RestaurantId", created.Restaurant.Id),
                new QueryParameter("@Email", email));

            Assert.Equal(1, restaurantInDatabase);
        }
        finally
        {
            if (createdRestaurantId is not null)
            {
                await DeleteRestaurantTestDataAsync(createdRestaurantId.Value);
            }
            else
            {
                await DeleteRestaurantTestDataByEmailAsync(email);
            }
        }
    }

    [Fact]
    public async Task DeleteRestaurant_WithoutApiKey_ShouldReturnUnauthorizedOrForbidden()
    {
        // Arrange
        var restaurantCountBefore = await CountAsync(
            """
            select count(*)
            from dbo.Restaurant
            where Id = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", 1));

        Assert.Equal(1, restaurantCountBefore);

        // Act
        var response = await client.DeleteAsync("/api/restaurants/1");

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Unauthorized ||
            response.StatusCode == HttpStatusCode.Forbidden,
            $"Expected 401 or 403, but got {(int)response.StatusCode} {response.StatusCode}");

        var restaurantCountAfter = await CountAsync(
            """
            select count(*)
            from dbo.Restaurant
            where Id = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", 1));

        Assert.Equal(1, restaurantCountAfter);
    }

    [Fact]
    public async Task PatchRestaurant_WithoutApiKey_ShouldReturnUnauthorizedOrForbidden()
    {
        // Arrange
        var oldName = await GetStringAsync(
            """
            select Name
            from dbo.Restaurant
            where Id = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", 1));

        Assert.Equal("Pizzi Flitzi", oldName);

        var dto = new RestaurantForUpdateDto
        {
            Name = "Updated Restaurant",
            Phone = "066099988877",
            Email = "updated@test.at",
            WebhookUrl = "https://webhook.site/updated",
            ImageUrl = "https://example.com/updated.jpg",
            Address = new AddressForUpdateDto
            {
                Country = "Austria",
                Street = "Neue Straße",
                StreetNumber = "99",
                City = "Linz",
                PostalCode = "4020",
                Coordinates = new CoordinatesDto
                {
                    Latitude = 48.3069m,
                    Longitude = 14.2858m
                }
            }
        };

        // Act
        var response = await client.PatchAsJsonAsync("/api/restaurants/1", dto);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Unauthorized ||
            response.StatusCode == HttpStatusCode.Forbidden,
            $"Expected 401 or 403, but got {(int)response.StatusCode} {response.StatusCode}");

        var newName = await GetStringAsync(
            """
            select Name
            from dbo.Restaurant
            where Id = @RestaurantId
            """,
            new QueryParameter("@RestaurantId", 1));

        Assert.Equal(oldName, newName);
    }

    private async Task<int> CountAsync(string sql, params QueryParameter[] parameters)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        int? result = await template.ExecuteScalarAsync<int>(sql, parameters);

        return result ?? 0;
    }

    private async Task<string?> GetStringAsync(string sql, params QueryParameter[] parameters)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        return await template.ExecuteScalarAsync<string>(sql, parameters);
    }

    private async Task ExecuteAsync(string sql, params QueryParameter[] parameters)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        await template.ExecuteAsync(sql, parameters);
    }

    private async Task DeleteRestaurantTestDataAsync(int restaurantId)
    {
        await ExecuteAsync(
            """
        delete from dbo.Restaurant
        where Id = @RestaurantId
        """,
            new QueryParameter("@RestaurantId", restaurantId));
    }

    private async Task DeleteRestaurantTestDataByEmailAsync(string email)
    {
        int? restaurantId;

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
            var template = new AdoTemplate(connectionFactory);

            restaurantId = await template.ExecuteScalarAsync<int>(
                """
                select Id
                from dbo.Restaurant
                where Email = @Email
                """,
                new QueryParameter("@Email", email));
        }

        if (restaurantId is not null && restaurantId.Value > 0)
        {
            await DeleteRestaurantTestDataAsync(restaurantId.Value);
        }
    }

    private async Task<List<(int Id, decimal MaxDistanceInKm)>> GetDeliveryTermsForRestaurantAsync(int restaurantId)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        var result = await template.QueryAsync(
            """
        select Id, MaxDistanceInKm
        from dbo.DeliveryTerms
        where RestaurantId = @RestaurantId
        """,
            row => (
                Id: (int)row["Id"],
                MaxDistanceInKm: (decimal)row["MaxDistanceInKm"]
            ),
            new QueryParameter("@RestaurantId", restaurantId));

        return result.ToList();
    }

    private async Task UpdateAllDeliveryTermsMaxDistanceAsync(int restaurantId, decimal maxDistanceInKm)
    {
        await ExecuteAsync(
            """
        update dbo.DeliveryTerms
        set MaxDistanceInKm = @MaxDistanceInKm
        where RestaurantId = @RestaurantId
        """,
            new QueryParameter("@MaxDistanceInKm", maxDistanceInKm),
            new QueryParameter("@RestaurantId", restaurantId));
    }

    private async Task UpdateDeliveryTermMaxDistanceAsync(int deliveryTermsId, decimal maxDistanceInKm)
    {
        await ExecuteAsync(
            """
        update dbo.DeliveryTerms
        set MaxDistanceInKm = @MaxDistanceInKm
        where Id = @DeliveryTermsId
        """,
            new QueryParameter("@MaxDistanceInKm", maxDistanceInKm),
            new QueryParameter("@DeliveryTermsId", deliveryTermsId));
    }

    private async Task<(decimal Latitude, decimal Longitude)?> GetRestaurantCoordinatesAsync(int restaurantId)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        var result = await template.QuerySingleAsync(
            """
        select Latitude, Longitude
        from dbo.Address
        where RestaurantId = @RestaurantId
        """,
            row => (
                Latitude: (decimal)row["Latitude"],
                Longitude: (decimal)row["Longitude"]
            ),
            new QueryParameter("@RestaurantId", restaurantId));

        return result;
    }
}