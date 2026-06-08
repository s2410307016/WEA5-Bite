using BITE.Application.Interfaces;
using BITE.Core.Entities;
using BITE.Core.Interfaces;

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

    public async Task<Restaurant> CreateRestaurantAsync(Restaurant restaurant)
    {
        return await restaurantDao.CreateAsync(restaurant);
    }

    public async Task<bool> UpdateRestaurantAsync(Restaurant restaurant)
    {
        if (!await RestaurantExistsAsync(restaurant.Id))
        {
            return false;
        }

        return await restaurantDao.UpdateAsync(restaurant);
    }

    public async Task<bool> DeleteRestaurantAsync(int restaurantId)
    {
        return await restaurantDao.DeleteAsync(restaurantId);
    }

    public async Task<bool> RestaurantExistsAsync(int restaurantId)
    {
        return await restaurantDao.FindByIdAsync(restaurantId) is not null;
    }
}