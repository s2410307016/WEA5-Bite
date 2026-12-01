using BITE.Application.Enums;
using BITE.Application.Services;
using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Models;
using BITE.Infrastructure.Interfaces;
using Moq;

namespace BITE.UnitTests;

public class OrderStatisticsTests
{
    private readonly Mock<IOrderDaoAsync> orders = new();
    private readonly Mock<IRestaurantDaoAsync> restaurants = new();

    [Fact]
    public async Task Statistics_AggregatesDaysAndStatuses_IncludingCancelledOrderValue()
    {
        var from = new DateOnly(2026, 12, 1);
        restaurants.Setup(d => d.FindByIdAsync(1)).ReturnsAsync(RestaurantSearchTests.Restaurant(1, 0));
        orders.Setup(d => d.FindStatisticsAsync(1,
                new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc)))
            .ReturnsAsync([
                new OrderStatisticsEntry(from.AddDays(1), OrderStatus.Cancelled, 1, 5m),
                new OrderStatisticsEntry(from, OrderStatus.Delivered, 2, 30m),
                new OrderStatisticsEntry(from, OrderStatus.Pending, 1, 10m)
            ]);

        var result = await new OrderStatisticsLogic(orders.Object, restaurants.Object)
            .GetStatisticsAsync(1, from, from.AddDays(1));

        Assert.True(result.IsSuccess);
        Assert.Equal(4, result.Value!.TotalOrders);
        Assert.Equal(45m, result.Value.TotalOrderValue);
        Assert.Equal(Enum.GetValues<OrderStatus>().Length, result.Value.ByStatus.Count);
        Assert.Equal(0, result.Value.ByStatus.Single(s => s.Status == OrderStatus.Preparing).Count);
        Assert.Equal(2, result.Value.ByStatus.Single(s => s.Status == OrderStatus.Delivered).Count);
        Assert.Equal(from, result.Value.ByDay[0].Date);
        Assert.Equal(3, result.Value.ByDay[0].Count);
        Assert.Equal(40m, result.Value.ByDay[0].TotalOrderValue);
    }

    [Fact]
    public async Task Statistics_EmptyPeriod_ReturnsZeros()
    {
        restaurants.Setup(d => d.FindByIdAsync(1)).ReturnsAsync(RestaurantSearchTests.Restaurant(1, 0));
        orders.Setup(d => d.FindStatisticsAsync(1, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync(Array.Empty<OrderStatisticsEntry>());
        var date = new DateOnly(2026, 12, 1);

        var result = await new OrderStatisticsLogic(orders.Object, restaurants.Object).GetStatisticsAsync(1, date, date);

        Assert.Equal(0, result.Value!.TotalOrders);
        Assert.Equal(0m, result.Value.TotalOrderValue);
        Assert.Empty(result.Value.ByDay);
        Assert.All(result.Value.ByStatus, s => Assert.Equal(0, s.Count));
    }

    [Fact]
    public async Task Statistics_RejectsInvalidDatesAndRestaurantBeforeQueryingOrders()
    {
        var logic = new OrderStatisticsLogic(orders.Object, restaurants.Object);
        var date = new DateOnly(2026, 12, 1);
        Assert.Equal(LogicStatus.InvalidInput, (await logic.GetStatisticsAsync(1, date.AddDays(1), date)).Status);
        Assert.Equal(LogicStatus.InvalidInput, (await logic.GetStatisticsAsync(0, date, date)).Status);
        Assert.Equal(LogicStatus.InvalidInput, (await logic.GetStatisticsAsync(1, date, DateOnly.MaxValue)).Status);
        restaurants.Setup(d => d.FindByIdAsync(123)).ReturnsAsync((Restaurant?)null);
        Assert.Equal(LogicStatus.NotFound, (await logic.GetStatisticsAsync(123, date, date)).Status);
        orders.Verify(d => d.FindStatisticsAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
    }
}
