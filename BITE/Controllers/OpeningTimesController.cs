using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/openingTimes")]
public class OpeningTimesController(IOpeningTimesLogic logic) : ControllerBase
{
    private readonly IOpeningTimesLogic logic = logic
        ?? throw new ArgumentNullException(nameof(logic));

    // GET /api/restaurants/{restaurantId}/openingTimes

    [HttpGet(Name = "GetAllOpeningTimesAsync")]
    public async Task<ActionResult<IEnumerable<OpeningTimesDto>>> GetAllOpeningTimesAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId)
    {
        var openingTimes = await logic.GetAllOpeningTimesAsync(restaurantId);

        return Ok(openingTimes.ToOpeningTimesDtoEnumeration());
    }

    //// GET /api/restaurants/{restaurantId}/openingTimes/{openingTimesId}

    //[HttpGet("{openingTimesId:int}")]
    //public async Task<ActionResult<OpeningTimesDto>> GetOpeningTimeByIdAsync(
    //    [FromRoute] int restaurantId,
    //    [FromRoute] int openingTimesId)
    //{
    //    var openingTime = await logic.GetOpeningTimeByIdAsync(
    //        restaurantId,
    //        openingTimesId);

    //    if (openingTime is null)
    //    {
    //        return NotFound(StatusInfo.InvalidOpeningTimesId(openingTimesId));
    //    }

    //    return Ok(openingTime.ToOpeningTimesDto());
    //}

    // POST /api/restaurants/{restaurantId}/openingTimes

    [RequireRestaurantApiKey]
    [HttpPost]
    public async Task<ActionResult<IEnumerable<OpeningTimesDto>>> CreateOpeningTimesAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId,
        [FromBody] IEnumerable<OpeningTimesForCreateDto> dtos)
    {
        IEnumerable<OpeningTimes> openingTimes = dtos
            .Select(dto => dto.ToOpeningTimes());

        var result = await logic.CreateOpeningTimesAsync(
            restaurantId,
            openingTimes);

        return result.Status switch
        {
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOpeningTimes(result.ErrorMessage)),
            LogicStatus.NotFound     => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
            LogicStatus.Forbidden    => Forbid(),
            LogicStatus.Success      => CreatedAtRoute(
                                            routeName: "GetAllOpeningTimesAsync",
                                            routeValues: new { restaurantId },
                                            value: result.Value!.ToOpeningTimesDtoEnumeration()),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // PUT /api/restaurants/{restaurantId}/openingTimes

    [RequireRestaurantApiKey]
    [HttpPut]
    public async Task<ActionResult<IEnumerable<OpeningTimesDto>>> UpdateOpeningTimesAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId,
        [FromBody] IEnumerable<OpeningTimesForCreateDto> dtos)
    {
        IEnumerable<OpeningTimes> openingTimes = dtos
            .Select(dto => dto.ToOpeningTimes());

        var result = await logic.UpdateOpeningTimesAsync(
            restaurantId,
            openingTimes);

        return result.Status switch
        {
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOpeningTimes(result.ErrorMessage)),
            LogicStatus.NotFound     => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
            LogicStatus.Forbidden    => Forbid(),
            LogicStatus.Success      => Ok(result.Value!.ToOpeningTimesDtoEnumeration()),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // DELETE /api/restaurants/{restaurantId}/openingTimes/{openingTimesId}

    [RequireRestaurantApiKey]
    [HttpDelete("{openingTimesId:int}")]
    public async Task<ActionResult> DeleteOpeningTimesAsync(
        [FromRoute, Range(1, int.MaxValue)] int restaurantId,
        [FromRoute, Range(1, int.MaxValue)] int openingTimesId)
    {
        var result = await logic.DeleteOpeningTimesAsync(
            restaurantId,
            openingTimesId);

        return result.Status switch
        {
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOpeningTimes(result.ErrorMessage)),
            LogicStatus.Conflict     => Conflict(StatusInfo.InvalidOpeningTimes(result.ErrorMessage)),
            LogicStatus.NotFound     => NotFound(StatusInfo.InvalidOpeningTimesId(openingTimesId)),
            LogicStatus.Forbidden    => Forbid(),
            LogicStatus.Success      => NoContent(),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    // GET /api/restaurants/{restaurantId}/openingTimes/effective?date=2026-12-24

    [HttpGet("effective")]
    public async Task<ActionResult<IEnumerable<OpeningTimesDto>>> GetEffectiveOpeningTimesAsync(
        [FromRoute] int restaurantId,
        [FromQuery] DateOnly date)
    {
        var result = await logic.GetEffectiveOpeningTimesAsync(restaurantId, date);

        return result.Status switch
        {
            LogicStatus.NotFound => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
            LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOpeningTimes(result.ErrorMessage)),
            LogicStatus.Success => Ok(result.Value!.ToOpeningTimesDtoEnumeration()),

            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}