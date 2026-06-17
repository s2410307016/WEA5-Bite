using BITE.Application.Results;
using BITE.Core.Entities;

namespace BITE.Application.Interfaces
{
    public interface IOpeningTimesLogic
    {
        Task<IEnumerable<OpeningTimes>> GetAllOpeningTimesAsync(int restaurantId);

        Task<LogicResultGeneric<IEnumerable<OpeningTimes>>> CreateOpeningTimesAsync(int restaurantId, IEnumerable<OpeningTimes> openingTimes);

        Task<LogicResultGeneric<IEnumerable<OpeningTimes>>> UpdateOpeningTimesAsync(int restaurantId, IEnumerable<OpeningTimes> openingTimes);

        Task<LogicResult> DeleteOpeningTimesAsync(int restaurantId, int openingTimesId);

        Task<OpeningTimes?> GetOpeningTimeByIdAsync(int restaurantId, int openingTimeId);
        Task<LogicResultGeneric<IEnumerable<OpeningTimes>>> GetEffectiveOpeningTimesAsync(int restaurantId, DateOnly date);
    }
}