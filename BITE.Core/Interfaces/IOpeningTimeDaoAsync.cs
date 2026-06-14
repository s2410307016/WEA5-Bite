using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IOpeningTimeDaoAsync
    {
        Task<IEnumerable<OpeningTimes>> FindByRestaurantIdAsync(int restaurantId);
        Task<OpeningTimes?> FindByIdAsync(int id);
        Task<OpeningTimes> CreateAsync(int restaurantId, OpeningTimes openingTime);
        Task ReplaceForRestaurantAsync(int restaurantId, IEnumerable<OpeningTimes> openingTimes);
        Task<bool> DeleteAsync(int id);

        // evtl. für spätere Öffnungszeiten-Prüfung?
        Task<IEnumerable<OpeningTimes>> FindEffectiveForDateAsync(int restaurantId, DateOnly date);
    }
}