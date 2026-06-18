using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services;

public class RestaurantLogic(IRestaurantDaoAsync restaurantDao) : IRestaurantLogic
{
    public async Task<IEnumerable<Restaurant>> GetRestaurantsAsync()
    {
        return await restaurantDao.FindAllAsync();
    }

    public async Task<Restaurant?> GetRestaurantByIdAsync(int restaurantId)
    {
        return await restaurantDao.FindByIdAsync(restaurantId);
    }

    public async Task<LogicResultGeneric<Restaurant>> CreateRestaurantAsync(Restaurant restaurant)
    {
        if (restaurant is null)
        {
            return LogicResultGeneric<Restaurant>.InvalidInput("Restaurant must not be null.");
        }

        if (string.IsNullOrWhiteSpace(restaurant.Name))
        {
            return LogicResultGeneric<Restaurant>.InvalidInput("Restaurant name must not be empty.");
        }

        var restaurants = await restaurantDao.FindAllAsync();

        if (restaurants.Any(r => string.Equals(r.Name, restaurant.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return LogicResultGeneric<Restaurant>.AlreadyExists(
                "Restaurant with this name already exists.");
        }

        var createdRestaurant = await restaurantDao.CreateAsync(restaurant);

        return LogicResultGeneric<Restaurant>.Success(createdRestaurant);
    }

    public async Task<LogicResult> UpdateRestaurantAsync(Restaurant restaurant)
    {
        if (restaurant is null)
        {
            return LogicResult.InvalidInput("Restaurant must not be null.");
        }

        if (restaurant.Id <= 0)
        {
            return LogicResult.InvalidInput("Invalid restaurant ID.");
        }

        if (string.IsNullOrWhiteSpace(restaurant.Name))
        {
            return LogicResult.InvalidInput("Restaurant name must not be empty.");
        }

        if (!await RestaurantExistsAsync(restaurant.Id))
        {
            return LogicResult.NotFound("Restaurant does not exist.");
        }

        bool updated = await restaurantDao.UpdateAsync(restaurant);

        if (!updated)
        {
            return LogicResult.InvalidInput("Restaurant could not be updated.");
        }

        return LogicResult.Success();
    }

    public async Task<LogicResult> DeleteRestaurantAsync(int restaurantId)
    {
        if (restaurantId <= 0)
        {
            return LogicResult.InvalidInput("Invalid restaurant ID.");
        }

        if (!await RestaurantExistsAsync(restaurantId))
        {
            return LogicResult.NotFound("Restaurant does not exist.");
        }

        bool deleted = await restaurantDao.DeleteAsync(restaurantId);

        if (!deleted)
        {
            return LogicResult.InvalidInput("Restaurant could not be deleted.");
        }

        return LogicResult.Success();
    }

    public async Task<bool> RestaurantExistsAsync(int restaurantId)
    {
        return await restaurantDao.FindByIdAsync(restaurantId) is not null;
    }

    public async Task<LogicResultGeneric<IEnumerable<Restaurant>>> GetNearbyRestaurantsAsync(
    Coordinates coordinates)
    {
        var restaurants = await restaurantDao.FindAllAsync();

        var nearbyRestaurants = restaurants
            .Where(r => r.Address is not null)
            .Where(r => r.DeliveryTerms.Any())
            .Where(r =>
            {
                decimal distance = DistanceCalculator.CalculateDistanceInKm(
                    coordinates,
                    r.Address.Coordinates
                );

                return r.DeliveryTerms.Any(d =>
                    distance <= d.MaxDistanceInKm);
            })
            .ToList();

        return LogicResultGeneric<IEnumerable<Restaurant>>.Success(nearbyRestaurants);
    }
}