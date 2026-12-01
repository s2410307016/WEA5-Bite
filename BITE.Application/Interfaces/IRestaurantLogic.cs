using BITE.Application.Results;
using BITE.Core.Entities;

namespace BITE.Application.Interfaces;

public interface IRestaurantLogic
{
    Task<IEnumerable<Restaurant>> GetRestaurantsAsync();
    Task<Restaurant?> GetRestaurantByIdAsync(int restaurantId);
    Task<LogicResultGeneric<Restaurant>> CreateRestaurantAsync(Restaurant restaurant);
    Task<LogicResult> UpdateRestaurantAsync(Restaurant restaurant);
    Task<LogicResult> DeleteRestaurantAsync(int restaurantId);
    Task<bool> RestaurantExistsAsync(int restaurantId);
    Task<LogicResultGeneric<IEnumerable<RestaurantSearchResult>>> GetNearbyRestaurantsAsync(
        Coordinates coordinates, bool onlyOpen = false, int? limit = null);
}
