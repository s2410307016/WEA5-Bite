using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IOpeningTimeDaoAsync
    {
        Task<IEnumerable<OpeningTime>> FindAllAsync();
        Task<IEnumerable<OpeningTime>> FindByRestaurantIdAsync(int restaurantId);
        Task<IEnumerable<OpeningTime>> FindEffectiveForDateAsync(int restaurantId, DateOnly date);
        Task<OpeningTime?> FindByIdAsync(int id);

        Task<OpeningTime> CreateAsync(int restaurantId, OpeningTime openingTime);
        Task<bool> UpdateAsync(OpeningTime openingTime);
        Task<bool> DeleteAsync(int id);

        Task ReplaceForRestaurantAsync(int restaurantId, IEnumerable<OpeningTime> openingTimes);
    }
}