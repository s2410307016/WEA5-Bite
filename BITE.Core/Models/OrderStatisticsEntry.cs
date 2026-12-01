using BITE.Core.Enums;

namespace BITE.Core.Models;

public record OrderStatisticsEntry(DateOnly Date, OrderStatus Status, int Count, decimal TotalOrderValue);
