using BITE.Core.Enums;

namespace BITE.Application.Results;

public record OrderStatisticsResult(
    int RestaurantId, DateOnly From, DateOnly To, int TotalOrders, decimal TotalOrderValue,
    IReadOnlyList<OrderStatusStatistics> ByStatus, IReadOnlyList<DailyOrderStatistics> ByDay);

public record OrderStatusStatistics(OrderStatus Status, int Count);
public record DailyOrderStatistics(DateOnly Date, int Count, decimal TotalOrderValue);
