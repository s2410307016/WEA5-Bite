using BITE.Api.Controllers;
using BITE.Core.Entities;
using BITE.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Tests.Api;

public class RestaurantControllerTests
{
    [Fact]
    public async Task FindAllAsync_ReturnsOkWithRestaurants()
    {
        var dao = new FakeRestaurantDao();
        var controller = new RestaurantController(dao);

        var result = await controller.GetAllRestaurants();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var restaurants = Assert.IsAssignableFrom<IEnumerable<Restaurant>>(okResult.Value);

        Assert.NotEmpty(restaurants);
        Assert.Contains(restaurants, r => r.Name == "Test Restaurant");
    }

    private class FakeRestaurantDao : IRestaurantDaoAsync
    {
        public Task<IEnumerable<Restaurant>> FindAllAsync()
        {
            IEnumerable<Restaurant> restaurants =
            [
                new Restaurant
                {
                    Id = 1,
                    OwnerId = 1,
                    Name = "Test Restaurant",
                    Phone = "0123456789",
                    Email = "test@restaurant.at",
                    WebhookUrl = "testWebhook",
                    ImageUrl = null,
                    Addresses = [],
                    OpeningTimes = [],
                    DeliveryTerms = [],
                    Menus = []
                }
            ];

            return Task.FromResult(restaurants);
        }

        // just here because the interface needs those implementations - Test aswell later
        public Task<Restaurant?> FindByIdAsync(int id) => Task.FromResult<Restaurant?>(null);

        public Task<Restaurant> CreateAsync(Restaurant restaurant) => Task.FromResult(restaurant);

        public Task<bool> UpdateAsync(Restaurant restaurant) => Task.FromResult(false);

        public Task<bool> DeleteAsync(int id) => Task.FromResult(false);
    }
}