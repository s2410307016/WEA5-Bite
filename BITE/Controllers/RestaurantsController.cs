using BITE.Api.Dtos;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantsController(IRestaurantLogic logic) : ControllerBase
{
    private readonly IRestaurantLogic logic = logic
        ?? throw new ArgumentNullException(nameof(logic));

    // GET /api/restaurants

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAllRestaurantsAsync()
    {
        var restaurants = await logic.GetRestaurantsAsync();

        return Ok(restaurants.ToRestaurantDtoEnumeration());
    }

    // GET /api/restaurants/{int:id}

    [HttpGet("{restaurantId:int}")]
    public async Task<ActionResult<RestaurantDto>> GetRestaurantByIdAsync(
        [FromRoute] int restaurantId)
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
    public async Task<ActionResult<RestaurantDto>> CreateRestaurantAsync(
        [FromBody] RestaurantForCreateDto restaurantDto)
    {
        var restaurant = restaurantDto.ToRestaurant();

        var result = await logic.CreateRestaurantAsync(restaurant);

        return result.Status switch
        {
            LogicStatus.AlreadyExists => Conflict(StatusInfo.RestaurantAlreadyExists(restaurantDto.Name)),
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurant(result.ErrorMessage)),
            LogicStatus.Forbidden => Forbid(),
            LogicStatus.Success => CreatedAtAction(
                    actionName: nameof(GetRestaurantByIdAsync),
                    routeValues: new { restaurantId = result.Value!.Id },
                    value: result.Value.ToRestaurantDto()),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // DELTE /api/restaurants/{id}

    [HttpDelete("{restaurantId:int}")]
    public async Task<ActionResult> DeleteRestaurantAsync(
        [FromRoute] int restaurantId)
    {
        var result = await logic.DeleteRestaurantAsync(restaurantId);

        return result.Status switch
        {
            LogicStatus.NotFound => NotFound(
                StatusInfo.InvalidRestaurantId(restaurantId)),

            LogicStatus.InvalidInput => BadRequest(
                StatusInfo.InvalidRestaurant(result.ErrorMessage)),

            LogicStatus.Forbidden => Forbid(),

            LogicStatus.Success => NoContent(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // PUT /api/restaurants/{id}

    [HttpPut("{restaurantId:int}")]
    public async Task<ActionResult> UpdateRestaurantAsync(
        [FromRoute] int restaurantId,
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
            LogicStatus.NotFound => NotFound(
                StatusInfo.InvalidRestaurantId(restaurantId)),

            LogicStatus.InvalidInput => BadRequest(
                StatusInfo.InvalidRestaurant(result.ErrorMessage)),

            LogicStatus.Forbidden => Forbid(),

            LogicStatus.Success => NoContent(),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
