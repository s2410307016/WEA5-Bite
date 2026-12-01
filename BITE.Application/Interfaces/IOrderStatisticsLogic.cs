using BITE.Application.Results;

namespace BITE.Application.Interfaces;

public interface IOrderStatisticsLogic
{
    Task<LogicResultGeneric<OrderStatisticsResult>> GetStatisticsAsync(int restaurantId, DateOnly from, DateOnly to);
}
