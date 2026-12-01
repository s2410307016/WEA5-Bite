using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Enums;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services;

public class OrderStatisticsLogic(IOrderDaoAsync orderDao, IRestaurantDaoAsync restaurantDao) : IOrderStatisticsLogic
{
    public async Task<LogicResultGeneric<OrderStatisticsResult>> GetStatisticsAsync(
        int restaurantId, DateOnly from, DateOnly to)
    {
        if (restaurantId <= 0 || from > to || to == DateOnly.MaxValue)
        {
            return LogicResultGeneric<OrderStatisticsResult>.InvalidInput(
                "A positive restaurant ID and a date range with from <= to < 9999-12-31 are required.");
        }

        if (await restaurantDao.FindByIdAsync(restaurantId) is null)
        {
            return LogicResultGeneric<OrderStatisticsResult>.NotFound("Restaurant does not exist.");
        }

        // OrderDate is stored in UTC. Include both selected UTC calendar dates.
        var entries = await orderDao.FindStatisticsAsync(restaurantId,
            from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

        var byStatus = Enum.GetValues<OrderStatus>()
            .Select(status => new OrderStatusStatistics(status,
                entries.Where(e => e.Status == status).Sum(e => e.Count)))
            .ToList();
        var byDay = entries.GroupBy(e => e.Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailyOrderStatistics(g.Key, g.Sum(e => e.Count), g.Sum(e => e.TotalOrderValue)))
            .ToList();

        return LogicResultGeneric<OrderStatisticsResult>.Success(new OrderStatisticsResult(
            restaurantId, from, to, entries.Sum(e => e.Count), entries.Sum(e => e.TotalOrderValue), byStatus, byDay));
    }
}
