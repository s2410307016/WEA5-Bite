using BITE.Api.Dtos;
using BITE.Api.Mapping;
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
                                                    [FromRoute]int restaurantId)
    {
        var restaurant = await logic.GetRestaurantByIdAsync(restaurantId);

        if (restaurant is null)
        {
            return NotFound();
        }

        return Ok(restaurant.ToRestaurantDto());
    }

    // POST /api/restaurants

    [HttpPost]
    public async Task<ActionResult<RestaurantForCreateDto>> CreateRestaurantAsync(
        [FromBody] RestaurantForCreateDto restaurantDto)
    {
        var restaurant = restaurantDto.ToRestaurant();

        var createdRestaurant = await logic.CreateRestaurantAsync(restaurant);

        return CreatedAtAction(
            nameof(GetRestaurantByIdAsync),
            new { restaurantId = createdRestaurant.Id },
            createdRestaurant.ToRestaurantDto());
    }

    // DELTE /api/restaurants/{id}

    [HttpDelete("{restaurantId:int}")]
    public async Task<ActionResult> DeleteRestaurantAsync(
                                        [FromRoute]int restaurantId)
    {
        bool deleted = await logic.DeleteRestaurantAsync(restaurantId);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    // PUT /api/restaurants/{id}
    [HttpPut("{restaurantId:int}")]
    public async Task<ActionResult> UpdateRestaurant(
                                        [FromRoute] int restaurantId,
                                        [FromBody] RestaurantForUpdateDto restaurantDto)
    {
        var restaurant = await logic.GetRestaurantByIdAsync(restaurantId);

        if (restaurant is null)
        {
            return NotFound();
        }

        restaurantDto.UpdateRestaurant(restaurant);

        bool updated = await logic.UpdateRestaurantAsync(restaurant);

        if(!updated)
        {
            return BadRequest();
        }

        return NoContent();
    }


}
