using BITE.Core.Entities;
using BITE.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BITE.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantController(IRestaurantDaoAsync retaurantDao) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult<IEnumerable<Restaurant>>> FindAllAsync()
    {
        var restaurants = await retaurantDao.FindAllAsync();

        return Ok(restaurants);
    }
}