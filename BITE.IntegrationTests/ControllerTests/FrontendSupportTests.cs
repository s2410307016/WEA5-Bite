using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BITE.Api.Dtos;
using BITE.Core.Enums;
using BITE.Infrastructure.Dal.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BITE.IntegrationTests;

public class FrontendSupportTests : IClassFixture<BiteWebApplicationFactory>, IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> app;
    private readonly HttpClient client;
    private readonly List<int> restaurantIds = [];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public FrontendSupportTests(BiteWebApplicationFactory factory)
    {
        app = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Cors:AllowedOrigins:0", "http://localhost:4200");
            builder.ConfigureServices(services => services.Replace(
                ServiceDescriptor.Singleton<TimeProvider>(new FixedTimeProvider())));
        });
        client = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
    }

    [Fact]
    public async Task Search_RespectsSpecialDates_SortsDistances_AndAcceptsOldRequestBody()
    {
        var near = await CreateRestaurantAsync(0.001m);
        var far = await CreateRestaurantAsync(0.01m);
        await ExecuteAsync("""
            insert into DeliveryTerms (RestaurantId, MinimumValue, DeliveryCosts, MaxDistanceInKm)
            values (@Near, 0, 0, 10), (@Far, 0, 0, 10);
            insert into OpeningTimes (RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed)
            values (@Near, 4, null, '08:00', '22:00', 0),
                   (@Near, null, '2026-12-24', null, null, 1),
                   (@Far, 4, null, '08:00', '22:00', 0),
                   (@Far, null, '2026-12-24', '11:00', '14:00', 0);
            """, new QueryParameter("@Near", near.Restaurant.Id), new QueryParameter("@Far", far.Restaurant.Id));

        var oldRequest = new DeliveryAddressForCreateDto
        {
            Street = "Test", StreetNumber = "1", City = "Test", PostalCode = "1234", Country = "AT",
            Coordinates = new CoordinatesDto { Latitude = 0, Longitude = 0 }
        };
        var response = await client.PostAsJsonAsync("/api/restaurants/search", oldRequest);
        response.EnsureSuccessStatusCode();
        var all = await response.Content.ReadFromJsonAsync<List<RestaurantSearchResultDto>>();
        Assert.NotNull(all);
        Assert.Equal(new[] { near.Restaurant.Id, far.Restaurant.Id }, all.Select(r => r.Id));
        Assert.False(all[0].IsOpen);
        Assert.True(all[1].IsOpen);
        Assert.True(all[0].DistanceInKm < all[1].DistanceInKm);

        response = await client.PostAsJsonAsync("/api/restaurants/search", new RestaurantSearchDto
        {
            Coordinates = oldRequest.Coordinates, OnlyOpen = true, Limit = 1
        });
        response.EnsureSuccessStatusCode();
        var open = await response.Content.ReadFromJsonAsync<List<RestaurantSearchResultDto>>();
        Assert.Equal(far.Restaurant.Id, Assert.Single(open!).Id);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"coordinates\":null}")]
    [InlineData("{\"coordinates\":{\"latitude\":91,\"longitude\":0}}")]
    [InlineData("{\"coordinates\":{\"latitude\":0,\"longitude\":0},\"limit\":0}")]
    public async Task Search_RejectsInvalidInput(string json)
    {
        var response = await client.PostAsync("/api/restaurants/search",
            new StringContent(json, System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Statistics_IsRestaurantScoped_UsesInclusiveUtcDates_AndOrdersExposeIds()
    {
        var restaurant = await CreateRestaurantAsync(0);
        var other = await CreateRestaurantAsync(1);
        await AddOrderAsync(restaurant.Restaurant.Id, "2090-01-01T00:00:00", OrderStatus.Pending, 10m);
        await AddOrderAsync(restaurant.Restaurant.Id, "2090-01-01T13:00:00", OrderStatus.Delivered, 20m);
        await AddOrderAsync(restaurant.Restaurant.Id, "2090-01-02T23:59:59.9999999", OrderStatus.Cancelled, 30m);
        await AddOrderAsync(restaurant.Restaurant.Id, "2089-12-31T23:59:59", OrderStatus.Delivered, 100m);
        await AddOrderAsync(restaurant.Restaurant.Id, "2090-01-03T00:00:00", OrderStatus.Delivered, 100m);
        await AddOrderAsync(other.Restaurant.Id, "2090-01-01T12:00:00", OrderStatus.Delivered, 500m);
        var url = $"/api/restaurants/{restaurant.Restaurant.Id}/orders/statistics?from=2090-01-01&to=2090-01-02";

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(url)).StatusCode);
        client.DefaultRequestHeaders.Add("X-Api-Key", other.ApiKey);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(url)).StatusCode);
        client.DefaultRequestHeaders.Remove("X-Api-Key");
        client.DefaultRequestHeaders.Add("X-Api-Key", restaurant.ApiKey);

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var stats = await response.Content.ReadFromJsonAsync<OrderStatisticsDto>(JsonOptions);
        Assert.Equal(restaurant.Restaurant.Id, stats!.RestaurantId);
        Assert.Equal(3, stats.TotalOrders);
        Assert.Equal(60m, stats.TotalOrderValue);
        Assert.Equal(2, stats.ByDay.Count);
        Assert.Equal(2, stats.ByDay[0].Count);
        Assert.Equal(1, stats.ByStatus.Single(s => s.Status == OrderStatus.Cancelled).Count);
        Assert.Equal(0, stats.ByStatus.Single(s => s.Status == OrderStatus.Preparing).Count);

        var orders = await client.GetFromJsonAsync<List<OrderForRestaurantDto>>(
            $"/api/restaurants/{restaurant.Restaurant.Id}/orders", JsonOptions);
        Assert.Equal(5, orders!.Count);
        Assert.All(orders, order => Assert.True(order.Id > 0));
        Assert.Equal(5, orders.Select(o => o.Id).Distinct().Count());

        response = await client.GetAsync($"/api/restaurants/{restaurant.Restaurant.Id}/orders/statistics?from=2091-01-01&to=2091-01-01");
        response.EnsureSuccessStatusCode();
        var empty = await response.Content.ReadFromJsonAsync<OrderStatisticsDto>(JsonOptions);
        Assert.Equal(0, empty!.TotalOrders);
        Assert.Empty(empty.ByDay);

        response = await client.GetAsync($"/api/restaurants/{restaurant.Restaurant.Id}/orders/statistics?from=0001-01-01&to=0001-01-01");
        response.EnsureSuccessStatusCode();
        Assert.Equal(0, (await response.Content.ReadFromJsonAsync<OrderStatisticsDto>(JsonOptions))!.TotalOrders);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?from=2090-01-01")]
    [InlineData("?from=invalid&to=2090-01-02")]
    [InlineData("?from=2090-01-02&to=2090-01-01")]
    public async Task Statistics_RejectsMissingOrInvalidDates(string query)
    {
        var restaurant = await CreateRestaurantAsync(0);
        client.DefaultRequestHeaders.Add("X-Api-Key", restaurant.ApiKey);
        var response = await client.GetAsync($"/api/restaurants/{restaurant.Restaurant.Id}/orders/statistics{query}");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("http://localhost:4200", true)]
    [InlineData("https://untrusted.example", false)]
    public async Task Cors_AllowsOnlyConfiguredOrigins_IncludingApiKeyPreflight(string origin, bool allowed)
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/restaurants/1/orders/1");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "PATCH");
        request.Headers.Add("Access-Control-Request-Headers", "content-type,x-api-key");
        var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
        if (allowed)
        {
            Assert.Equal(origin, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
            Assert.Contains("PATCH", string.Join(",", response.Headers.GetValues("Access-Control-Allow-Methods")));
            Assert.Contains("x-api-key", string.Join(",", response.Headers.GetValues("Access-Control-Allow-Headers")).ToLowerInvariant());
        }
    }

    private async Task<RestaurantCreatedDto> CreateRestaurantAsync(decimal latitude)
    {
        var response = await client.PostAsJsonAsync("/api/restaurants", new RestaurantForCreateDto
        {
            Name = $"Frontend test {Guid.NewGuid():N}", Email = $"test-{Guid.NewGuid():N}@example.invalid",
            WebhookUrl = "https://example.invalid/webhook",
            Address = new AddressForCreateDto
            {
                Street = "Test", StreetNumber = "1", City = "Test", PostalCode = "1234", Country = "AT",
                Coordinates = new CoordinatesDto { Latitude = latitude, Longitude = 0 }
            }
        });
        response.EnsureSuccessStatusCode();
        var restaurant = (await response.Content.ReadFromJsonAsync<RestaurantCreatedDto>())!;
        restaurantIds.Add(restaurant.Restaurant.Id);
        return restaurant;
    }

    private Task AddOrderAsync(int restaurantId, string date, OrderStatus status, decimal price) => ExecuteAsync("""
        insert into Orders (RestaurantId, OrderDate, OrderStatus, TotalPrice, Phone, Email, CustomerOrderToken)
        values (@RestaurantId, convert(datetime2, @Date), @Status, @Price, '123', 'test@example.invalid', @Token);
        insert into DeliveryAddress (OrderId, Street, StreetNumber, City, PostalCode, Country, Latitude, Longitude)
        values (cast(scope_identity() as int), 'Test', '1', 'Test', '1234', 'AT', 0, 0);
        """, new QueryParameter("@RestaurantId", restaurantId), new QueryParameter("@Date", date),
        new QueryParameter("@Status", (int)status), new QueryParameter("@Price", price),
        new QueryParameter("@Token", Guid.NewGuid().ToString("N")));

    private async Task ExecuteAsync(string sql, params QueryParameter[] parameters)
    {
        using var scope = app.Services.CreateScope();
        var template = new AdoTemplate(scope.ServiceProvider.GetRequiredService<IConnectionFactory>());
        await template.ExecuteAsync(sql, parameters);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        try
        {
            foreach (var id in restaurantIds)
            {
                await ExecuteAsync("delete from Orders where RestaurantId = @Id; delete from Restaurant where Id = @Id;",
                    new QueryParameter("@Id", id));
            }
        }
        finally
        {
            client.Dispose();
            await app.DisposeAsync();
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 24, 11, 0, 0, TimeSpan.Zero);
    }
}
