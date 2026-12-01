using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantsController(IRestaurantLogic logic, IApiKeyService apiKeyService) : ControllerBase
{
    private readonly IRestaurantLogic logic = logic
        ?? throw new ArgumentNullException(nameof(logic));

    private readonly IApiKeyService apiKeyService = apiKeyService
        ?? throw new ArgumentNullException(nameof(apiKeyService));

    // GET /api/restaurants

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAllRestaurantsAsync()
    {
        var restaurants = await logic.GetRestaurantsAsync();

        return Ok(restaurants.ToRestaurantDtoEnumeration());
    }

    // GET /api/restaurants/{int:id}

    [HttpGet("{restaurantId:int}")]
    [ActionName(nameof(GetRestaurantByIdAsync))]
    public async Task<ActionResult<RestaurantDto>> GetRestaurantByIdAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId)
    {
        var restaurant = await logic.GetRestaurantByIdAsync(restaurantId);

        if (restaurant is null)
        {
            return NotFound(StatusInfo.InvalidRestaurantId(restaurantId));
        }

        return Ok(restaurant.ToRestaurantDto());
    }

    // POST /api/restaurants

    [HttpPost]
    public async Task<ActionResult<RestaurantCreatedDto>> CreateRestaurantAsync(
        [FromBody] RestaurantForCreateDto restaurantDto)
    {
        var restaurant = restaurantDto.ToRestaurant();

        string apiKey = apiKeyService.GenerateApiKey();
        restaurant.ApiKeyHash = apiKeyService.HashApiKey(apiKey);

        var result = await logic.CreateRestaurantAsync(restaurant);

        return result.Status switch
        {
            LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidRestaurant(result.ErrorMessage)),
            LogicStatus.AlreadyExists => Conflict(StatusInfo.RestaurantAlreadyExists(restaurantDto.Name)),
            LogicStatus.Forbidden     => Forbid(),
            LogicStatus.Success       => CreatedAtAction(
                                            actionName: nameof(GetRestaurantByIdAsync),
                                            routeValues: new { restaurantId = result.Value!.Id },
                                            value: new RestaurantCreatedDto
                                            {
                                                Restaurant = result.Value.ToRestaurantDto(),
                                                ApiKey = apiKey
                                            }),
                                    _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // DELTE /api/restaurants/{id}

    [RequireRestaurantApiKey]
    [HttpDelete("{restaurantId:int}")]
    public async Task<ActionResult> DeleteRestaurantAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId)
    {
        var result = await logic.DeleteRestaurantAsync(restaurantId);

        return result.Status switch
        {
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurant(result.ErrorMessage)),
            LogicStatus.NotFound     => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
            LogicStatus.Forbidden    => Forbid(),
            LogicStatus.Success      => NoContent(),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // PATCH /api/restaurants/{id}

    [RequireRestaurantApiKey]
    [HttpPatch("{restaurantId:int}")]
    public async Task<ActionResult> UpdateRestaurantAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId,
        [FromBody] RestaurantForUpdateDto restaurantDto)
    {
        var restaurant = await logic.GetRestaurantByIdAsync(restaurantId);

        if (restaurant is null)
        {
            return NotFound(StatusInfo.InvalidRestaurantId(restaurantId));
        }

        restaurantDto.UpdateRestaurant(restaurant);

        var result = await logic.UpdateRestaurantAsync(restaurant);

        return result.Status switch
        {
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurant(result.ErrorMessage)),
            LogicStatus.NotFound     => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
            LogicStatus.Forbidden    => Forbid(),
            LogicStatus.Success      => NoContent(),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // POST /api/restaurants/search

    [HttpPost("search")]
    public async Task<ActionResult<IEnumerable<RestaurantSearchResultDto>>> GetNearbyRestaurantsAsync(
        [FromBody] RestaurantSearchDto dto)
    {
        var coordinates = dto.Coordinates.ToCoordinates();

        var result = await logic.GetNearbyRestaurantsAsync(coordinates, dto.OnlyOpen, dto.Limit);

        return result.Status switch
        {
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurant(result.ErrorMessage)),
            LogicStatus.Success      => Ok(result.Value!.Select(r => r.ToRestaurantSearchResultDto())),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
