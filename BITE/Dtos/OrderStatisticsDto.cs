using BITE.Core.Enums;

namespace BITE.Api.Dtos;

public record OrderStatisticsDto(
    int RestaurantId, DateOnly From, DateOnly To, int TotalOrders, decimal TotalOrderValue,
    IReadOnlyList<OrderStatusStatisticsDto> ByStatus, IReadOnlyList<DailyOrderStatisticsDto> ByDay);

public record OrderStatusStatisticsDto(OrderStatus Status, int Count);
public record DailyOrderStatisticsDto(DateOnly Date, int Count, decimal TotalOrderValue);
