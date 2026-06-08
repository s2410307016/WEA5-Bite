using BITE.Api.Dtos;
using BITE.Api.Mapping;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantController(IRestaurantLogic logic) : ControllerBase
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
}