using BITE.Application.Enums;
using BITE.Application.Services;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;
using Moq;

namespace BITE.UnitTests;

public class RestaurantSearchTests
{
    private readonly Mock<IRestaurantDaoAsync> restaurants = new();
    private readonly Mock<IOpeningTimeDaoAsync> openingTimes = new();

    [Fact]
    public async Task Search_SortsByDistance_ExcludesOutsideDeliveryArea_AndLimitsAfterOpenFilter()
    {
        var closed = Restaurant(1, 0.001m);
        var far = Restaurant(2, 0.02m);
        var near = Restaurant(3, 0.01m);
        var outside = Restaurant(4, 1m);
        var noDeliveryTerms = Restaurant(5, 0m);
        noDeliveryTerms.DeliveryTerms.Clear();
        restaurants.Setup(d => d.FindAllAsync()).ReturnsAsync([far, outside, closed, noDeliveryTerms, near]);
        openingTimes.Setup(d => d.FindEffectiveForDateAsync(It.IsAny<int>(), It.IsAny<DateOnly>()))
            .ReturnsAsync([new OpeningTimes { Open = new(8, 0), Close = new(22, 0) }]);
        openingTimes.Setup(d => d.FindEffectiveForDateAsync(1, It.IsAny<DateOnly>()))
            .ReturnsAsync([new OpeningTimes { IsClosed = true }]);

        var logic = CreateLogic(11, 0);
        var all = await logic.GetNearbyRestaurantsAsync(new Coordinates(0, 0));
        Assert.Equal(new[] { 1, 3, 2 }, all.Value!.Select(r => r.Restaurant.Id));
        Assert.False(all.Value!.First().IsOpen);
        Assert.True(all.Value!.Last().DistanceInKm > all.Value!.First().DistanceInKm);

        var filtered = await logic.GetNearbyRestaurantsAsync(new Coordinates(0, 0), onlyOpen: true, limit: 1);
        Assert.Equal(3, Assert.Single(filtered.Value!).Restaurant.Id);
    }

    [Theory]
    [InlineData(9, 59, false)]
    [InlineData(10, 0, true)]
    [InlineData(12, 59, true)]
    [InlineData(13, 0, false)]
    [InlineData(15, 59, false)]
    [InlineData(16, 0, true)]
    [InlineData(21, 0, false)]
    public async Task Search_UsesViennaTime_AndRespectsLunchBreakAndClosingBoundary(int utcHour, int minute, bool expected)
    {
        restaurants.Setup(d => d.FindAllAsync()).ReturnsAsync([Restaurant(1, 0m)]);
        openingTimes.Setup(d => d.FindEffectiveForDateAsync(1, new DateOnly(2026, 12, 24)))
            .ReturnsAsync([
                new OpeningTimes { Open = new(11, 0), Close = new(14, 0) },
                new OpeningTimes { Open = new(17, 0), Close = new(22, 0) }
            ]);

        var result = await CreateLogic(utcHour, minute).GetNearbyRestaurantsAsync(new Coordinates(0, 0));
        Assert.Equal(expected, Assert.Single(result.Value!).IsOpen);
    }

    [Fact]
    public async Task Search_UsesLocalCalendarDateAtMidnight_AndTreatsNoOpeningTimesAsClosed()
    {
        restaurants.Setup(d => d.FindAllAsync()).ReturnsAsync([Restaurant(1, 0m)]);
        openingTimes.Setup(d => d.FindEffectiveForDateAsync(1, new DateOnly(2026, 12, 25)))
            .ReturnsAsync([]);

        var result = await CreateLogic(23, 30).GetNearbyRestaurantsAsync(new Coordinates(0, 0), true);
        Assert.Empty(result.Value!);
        openingTimes.Verify(d => d.FindEffectiveForDateAsync(1, new DateOnly(2026, 12, 25)), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task Search_RejectsInvalidLimits(int limit)
    {
        var result = await CreateLogic(11, 0).GetNearbyRestaurantsAsync(new Coordinates(0, 0), limit: limit);
        Assert.Equal(LogicStatus.InvalidInput, result.Status);
        restaurants.Verify(d => d.FindAllAsync(), Times.Never);
    }

    private RestaurantLogic CreateLogic(int hour, int minute) => new(restaurants.Object, openingTimes.Object,
        new FixedTimeProvider(new DateTimeOffset(2026, 12, 24, hour, minute, 0, TimeSpan.Zero)),
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Vienna"));

    internal static Restaurant Restaurant(int id, decimal latitude) => new()
    {
        Id = id, Name = $"Restaurant {id}", Email = "test@example.invalid", ApiKeyHash = "hash",
        WebhookUrl = "https://example.invalid/webhook",
        Address = new Address
        {
            Street = "Test", StreetNumber = "1", City = "Test", Country = "AT", PostalCode = "1234",
            Coordinates = new Coordinates(latitude, 0)
        },
        DeliveryTerms = [new DeliveryTerms { MaxDistanceInKm = 10, DeliveryCosts = 2, MinimumValue = 0 }]
    };

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
