using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IOpeningTimeDaoAsync
    {
        Task<IEnumerable<OpeningTimes>> FindAllAsync();
        Task<IEnumerable<OpeningTimes>> FindByRestaurantIdAsync(int restaurantId);
        Task<IEnumerable<OpeningTimes>> FindEffectiveForDateAsync(int restaurantId, DateOnly date);
        Task<OpeningTimes?> FindByIdAsync(int id);

        Task<OpeningTimes> CreateAsync(int restaurantId, OpeningTimes openingTime);
        Task<bool> UpdateAsync(OpeningTimes openingTime);
        Task<bool> DeleteAsync(int id);

        Task ReplaceForRestaurantAsync(int restaurantId, IEnumerable<OpeningTimes> openingTimes);
    }
}