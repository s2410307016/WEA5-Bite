using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services;

public class RestaurantLogic(
    IRestaurantDaoAsync restaurantDao,
    IOpeningTimeDaoAsync openingTimeDao,
    TimeProvider timeProvider,
    TimeZoneInfo restaurantTimeZone) : IRestaurantLogic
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

    public async Task<LogicResultGeneric<IEnumerable<RestaurantSearchResult>>> GetNearbyRestaurantsAsync(
        Coordinates coordinates, bool onlyOpen = false, int? limit = null)
    {
        if (coordinates is null || limit is < 1 or > 100)
        {
            return LogicResultGeneric<IEnumerable<RestaurantSearchResult>>.InvalidInput(
                "Coordinates are required and limit must be between 1 and 100.");
        }

        // All restaurants currently share the configured business time zone.
        var localNow = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), restaurantTimeZone);
        var date = DateOnly.FromDateTime(localNow.DateTime);
        var time = TimeOnly.FromDateTime(localNow.DateTime);
        var restaurants = await restaurantDao.FindAllAsync();
        var candidates = restaurants
            .Where(r => r.Address is not null)
            .Select(r => new
            {
                Restaurant = r,
                Distance = DistanceCalculator.CalculateDistanceInKm(coordinates, r.Address.Coordinates)
            })
            .Where(r => r.Restaurant.DeliveryTerms.Any(d => r.Distance <= d.MaxDistanceInKm))
            .OrderBy(r => r.Distance)
            .ThenBy(r => r.Restaurant.Id)
            .ToList();

        var results = new List<RestaurantSearchResult>();
        foreach (var candidate in candidates)
        {
            var openingTimes = (await openingTimeDao.FindEffectiveForDateAsync(
                candidate.Restaurant.Id, date)).ToList();
            // Special-date rules are resolved by the DAO. A closed day takes precedence.
            bool isOpen = !openingTimes.Any(o => o.IsClosed)
                && openingTimes.Any(o => o.Open is { } open && o.Close is { } close
                    && open <= time && time < close);

            if (onlyOpen && !isOpen)
            {
                continue;
            }

            results.Add(new RestaurantSearchResult(candidate.Restaurant, candidate.Distance, isOpen));
            if (results.Count == limit)
            {
                break;
            }
        }

        return LogicResultGeneric<IEnumerable<RestaurantSearchResult>>.Success(results);
    }
}
