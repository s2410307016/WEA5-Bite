using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using BITE.Api.Dtos;
using BITE.Infrastructure.Dal.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace BITE.IntegrationTests;

public class OpeningTimesControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    private const string ApiKeyHeaderName = "X-Api-Key";

    public OpeningTimesControllerTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }

    [Fact]
    public async Task GetEffectiveOpeningTimes_WithSpecialDate_ShouldReturnSpecialDateInsteadOfNormalWeekday()
    {
        // Arrange
        int? restaurantId = null;

        try
        {
            var createdRestaurant = await CreateTestRestaurantAsync();
            restaurantId = createdRestaurant.Restaurant.Id;

            AddApiKey(createdRestaurant.ApiKey);

            var specialDate = new DateOnly(2026, 12, 24);
            Assert.Equal(DayOfWeek.Thursday, specialDate.DayOfWeek);

            var openingTimes = new[]
            {
                new OpeningTimesForCreateDto
                {
                    DayOfWeek = DayOfWeek.Thursday,
                    Date = null,
                    Open = new TimeOnly(8, 0),
                    Close = new TimeOnly(22, 0),
                    IsClosed = false
                },
                new OpeningTimesForCreateDto
                {
                    DayOfWeek = null,
                    Date = specialDate,
                    Open = new TimeOnly(10, 0),
                    Close = new TimeOnly(14, 0),
                    IsClosed = false
                }
            };

            var createResponse = await client.PostAsJsonAsync(
                $"/api/restaurants/{restaurantId.Value}/openingTimes",
                openingTimes);

            var createBody = await createResponse.Content.ReadAsStringAsync();

            Assert.True(
                createResponse.StatusCode == HttpStatusCode.Created,
                $"POST openingTimes failed. Expected 201 Created but got {(int)createResponse.StatusCode} {createResponse.StatusCode}. Body: {createBody}");

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act

            var effectiveUrl = $"/api/restaurants/{restaurantId.Value}/openingTimes/effective?date=2026-12-24";

            var response = await client.GetAsync(effectiveUrl);

            var body = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.StatusCode == HttpStatusCode.OK,
                $"GET effective failed. Url: {effectiveUrl}. Expected 200 OK but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");

            //var response = await client.GetAsync(
            //    $"/api/restaurants/{restaurantId.Value}/openingTimes/effective?date={ToQueryDate(specialDate)}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.StatusCode == HttpStatusCode.OK,
                $"Expected OK but got {(int)response.StatusCode} {response.StatusCode}. Body: {json}");

            var effectiveOpeningTimes =
                JsonSerializer.Deserialize<List<OpeningTimesDto>>(json, JsonOptions);

            Assert.NotNull(effectiveOpeningTimes);
            Assert.Single(effectiveOpeningTimes);

            var effective = effectiveOpeningTimes.Single();

            Assert.Equal(specialDate, effective.Date);
            Assert.Null(effective.DayOfWeek);
            Assert.Equal(new TimeOnly(10, 0), effective.Open);
            Assert.Equal(new TimeOnly(14, 0), effective.Close);
            Assert.False(effective.IsClosed);

            Assert.DoesNotContain(effectiveOpeningTimes, o =>
                o.DayOfWeek == DayOfWeek.Thursday &&
                o.Open == new TimeOnly(8, 0) &&
                o.Close == new TimeOnly(22, 0));
        }
        finally
        {
            if (restaurantId is not null)
            {
                await DeleteRestaurantTestDataAsync(restaurantId.Value);
            }
        }
    }

    [Fact]
    public async Task GetEffectiveOpeningTimes_WithoutSpecialDate_ShouldReturnNormalWeekday()
    {
        // Arrange
        int? restaurantId = null;

        try
        {
            var createdRestaurant = await CreateTestRestaurantAsync();
            restaurantId = createdRestaurant.Restaurant.Id;

            AddApiKey(createdRestaurant.ApiKey);

            var normalThursday = new DateOnly(2026, 12, 17);
            Assert.Equal(DayOfWeek.Thursday, normalThursday.DayOfWeek);

            var openingTimes = new[]
            {
                new OpeningTimesForCreateDto
                {
                    DayOfWeek = DayOfWeek.Thursday,
                    Date = null,
                    Open = new TimeOnly(8, 0),
                    Close = new TimeOnly(22, 0),
                    IsClosed = false
                }
            };

            var createResponse = await client.PostAsJsonAsync(
                $"/api/restaurants/{restaurantId.Value}/openingTimes",
                openingTimes);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act
            var response = await client.GetAsync(
                $"/api/restaurants/{restaurantId.Value}/openingTimes/effective?date={ToQueryDate(normalThursday)}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var effectiveOpeningTimes = await response.Content.ReadFromJsonAsync<List<OpeningTimesDto>>(JsonOptions);

            Assert.NotNull(effectiveOpeningTimes);
            Assert.Single(effectiveOpeningTimes);

            var effective = effectiveOpeningTimes.Single();

            Assert.Null(effective.Date);
            Assert.Equal(DayOfWeek.Thursday, effective.DayOfWeek);
            Assert.Equal(new TimeOnly(8, 0), effective.Open);
            Assert.Equal(new TimeOnly(22, 0), effective.Close);
            Assert.False(effective.IsClosed);
        }
        finally
        {
            if (restaurantId is not null)
            {
                await DeleteRestaurantTestDataAsync(restaurantId.Value);
            }
        }
    }

    [Fact]
    public async Task GetEffectiveOpeningTimes_WithSpecialClosedDate_ShouldReturnClosedSpecialDateInsteadOfNormalWeekday()
    {
        // Arrange
        int? restaurantId = null;

        try
        {
            var createdRestaurant = await CreateTestRestaurantAsync();
            restaurantId = createdRestaurant.Restaurant.Id;

            AddApiKey(createdRestaurant.ApiKey);

            var specialDate = new DateOnly(2026, 12, 24);
            Assert.Equal(DayOfWeek.Thursday, specialDate.DayOfWeek);

            var openingTimes = new[]
            {
                new OpeningTimesForCreateDto
                {
                    DayOfWeek = DayOfWeek.Thursday,
                    Date = null,
                    Open = new TimeOnly(8, 0),
                    Close = new TimeOnly(22, 0),
                    IsClosed = false
                },
                new OpeningTimesForCreateDto
                {
                    DayOfWeek = null,
                    Date = specialDate,
                    Open = null,
                    Close = null,
                    IsClosed = true
                }
            };

            var createResponse = await client.PostAsJsonAsync(
                $"/api/restaurants/{restaurantId.Value}/openingTimes",
                openingTimes);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act
            var response = await client.GetAsync(
                $"/api/restaurants/{restaurantId.Value}/openingTimes/effective?date={ToQueryDate(specialDate)}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var effectiveOpeningTimes = await response.Content.ReadFromJsonAsync<List<OpeningTimesDto>>(JsonOptions);

            Assert.NotNull(effectiveOpeningTimes);
            Assert.Single(effectiveOpeningTimes);

            var effective = effectiveOpeningTimes.Single();

            Assert.Equal(specialDate, effective.Date);
            Assert.Null(effective.DayOfWeek);
            Assert.Null(effective.Open);
            Assert.Null(effective.Close);
            Assert.True(effective.IsClosed);
        }
        finally
        {
            if (restaurantId is not null)
            {
                await DeleteRestaurantTestDataAsync(restaurantId.Value);
            }
        }
    }

    private async Task<RestaurantCreatedDto> CreateTestRestaurantAsync()
    {
        var dto = new RestaurantForCreateDto
        {
            Name = $"OpeningTimes Test Restaurant {Guid.NewGuid()}",
            Phone = "06601234567",
            Email = $"openingtimes-test-{Guid.NewGuid()}@restaurant.at",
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

        var response = await client.PostAsJsonAsync("/api/restaurants", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<RestaurantCreatedDto>(JsonOptions);

        Assert.NotNull(created);
        Assert.NotNull(created.Restaurant);
        Assert.True(created.Restaurant.Id > 0);
        Assert.False(string.IsNullOrWhiteSpace(created.ApiKey));

        return created;
    }

    private void AddApiKey(string apiKey)
    {
        client.DefaultRequestHeaders.Remove(ApiKeyHeaderName);
        client.DefaultRequestHeaders.Add(ApiKeyHeaderName, apiKey);
    }

    private static string ToQueryDate(DateOnly date)
    {
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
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

    private async Task ExecuteAsync(string sql, params QueryParameter[] parameters)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var connectionFactory = scope.ServiceProvider.GetRequiredService<IConnectionFactory>();
        var template = new AdoTemplate(connectionFactory);

        await template.ExecuteAsync(sql, parameters);
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters =
    {
        new JsonStringEnumConverter()
    }
    };
}