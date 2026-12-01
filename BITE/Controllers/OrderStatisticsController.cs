using System.ComponentModel.DataAnnotations;
using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BITE.Api.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/orders/statistics")]
public class OrderStatisticsController(IOrderStatisticsLogic logic) : ControllerBase
{
    [HttpGet]
    [RequireRestaurantApiKey]
    public async Task<ActionResult<OrderStatisticsDto>> GetStatisticsAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId,
        [FromQuery, BindRequired] DateOnly from,
        [FromQuery, BindRequired] DateOnly to)
    {
        var result = await logic.GetStatisticsAsync(restaurantId, from, to);
        if (result.Status == LogicStatus.InvalidInput)
        {
            return BadRequest(new ProblemDetails { Title = "Invalid statistics request", Detail = result.ErrorMessage });
        }
        if (result.Status == LogicStatus.NotFound)
        {
            return NotFound(new ProblemDetails { Title = "Restaurant not found" });
        }
        if (!result.IsSuccess)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        var statistics = result.Value!;
        return Ok(new OrderStatisticsDto(statistics.RestaurantId, statistics.From, statistics.To,
            statistics.TotalOrders, statistics.TotalOrderValue,
            statistics.ByStatus.Select(s => new OrderStatusStatisticsDto(s.Status, s.Count)).ToList(),
            statistics.ByDay.Select(d => new DailyOrderStatisticsDto(d.Date, d.Count, d.TotalOrderValue)).ToList()));
    }
}
