using BITE.Core.Entities;

namespace BITE.Infrastructure.Interfaces
{
    public interface IOpeningTimeDaoAsync
    {
        Task<IEnumerable<OpeningTimes>> FindByRestaurantIdAsync(int restaurantId);
        Task<OpeningTimes?> FindByIdAsync(int id);
        Task<OpeningTimes?> FindByRestaurantIdAndOpeningTimeIdAsync(int restaurantId, int openingTimeId);
        Task<OpeningTimes> CreateAsync(int restaurantId, OpeningTimes openingTime);
        Task ReplaceForRestaurantAsync(int restaurantId, IEnumerable<OpeningTimes> openingTimes);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<OpeningTimes>> FindEffectiveForDateAsync(int restaurantId, DateOnly date);
    }
}