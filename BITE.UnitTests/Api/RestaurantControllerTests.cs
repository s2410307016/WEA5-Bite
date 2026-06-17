using BITE.Api.Controllers;
using BITE.Api.Dtos;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BITE.UnitTests;

public class RestaurantsControllerTests
{
    [Fact]
    public async Task GetRestaurantById_WithExistingRestaurant_ShouldReturnOk()
    {
        // Arrange
        var logicMock = new Mock<IRestaurantLogic>();
        var apiKeyServiceMock = new Mock<IApiKeyService>();

        var restaurant = new Restaurant
        {
            Id = 1,
            Name = "Pizzi Flitzi",
            Phone = "456789123",
            Email = "pflitzi@test.at",
            ApiKeyHash = "hash",
            WebhookUrl = "webhook",
            ImageUrl = "image",
            Address = new Address
            {
                Id = 1,
                RestaurantId = 1,
                Country = "Austria",
                Street = "Schnellstraße",
                StreetNumber = "10",
                City = "Enns",
                PostalCode = "4470",
                Coordinates = new Coordinates
                (
                    69.420000m, 67.670000m
                )
            },
            OpeningTimes = [],
            DeliveryTerms = [],
            Menus = []
        };

        logicMock
            .Setup(l => l.GetRestaurantByIdAsync(1))
            .ReturnsAsync(restaurant);

        var controller = new RestaurantsController(
            logicMock.Object,
            apiKeyServiceMock.Object);

        // Act
        var result = await controller.GetRestaurantByIdAsync(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<RestaurantDto>(okResult.Value);

        Assert.Equal(1, dto.Id);
        Assert.Equal("Pizzi Flitzi", dto.Name);
    }

    [Fact]
    public async Task GetRestaurantById_WithMissingRestaurant_ShouldReturnNotFound()
    {
        // Arrange
        var logicMock = new Mock<IRestaurantLogic>();
        var apiKeyServiceMock = new Mock<IApiKeyService>();

        logicMock
            .Setup(l => l.GetRestaurantByIdAsync(999))
            .ReturnsAsync((Restaurant?)null);

        var controller = new RestaurantsController(
            logicMock.Object,
            apiKeyServiceMock.Object);

        // Act
        var result = await controller.GetRestaurantByIdAsync(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}