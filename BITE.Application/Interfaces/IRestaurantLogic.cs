using BITE.Core.Entities;

namespace BITE.Application.Interfaces;

public interface IRestaurantLogic
{
    Task<IEnumerable<Restaurant>> GetRestaurantsAsync();
    Task<Restaurant?> GetRestaurantByIdAsync(int restaurantId);
    Task<Restaurant> CreateRestaurantAsync(Restaurant restaurant);
    Task<bool> UpdateRestaurantAsync(Restaurant restaurant);
    Task<bool> DeleteRestaurantAsync(int restaurantId);
    Task<bool> RestaurantExistsAsync(int restaurantId);
}