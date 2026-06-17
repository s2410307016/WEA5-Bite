using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/deliveryTerms")]
    public class DeliveryTermsController(IDeliveryTermsLogic logic) : ControllerBase
    {
        private readonly IDeliveryTermsLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET api/restaurants/{restaurantId}/deliveryTerms

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeliveryTermsDto>>> GetAllDeliveryTermsAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId)
        {
            var deliveryTerms = await logic.GetAllDeliveryTermsAsync(restaurantId);

            return Ok(deliveryTerms.ToDeliveryTermsDtoEnumeration());
        }

        // GET api/restaurants/{restaurantId}/deliveryTerms/{deliveryTermsId}

        [HttpGet("{deliveryTermsId:int}")]
        [ActionName(nameof(GetDeliveryTermsByIdAsync))]
        public async Task<ActionResult<DeliveryTermsDto>> GetDeliveryTermsByIdAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int deliveryTermsId)
        {
            var result = await logic.GetDeliveryTermsByIdAsync(
                restaurantId,
                deliveryTermsId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidDeliveryTerms(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidDeliveryTermsId(deliveryTermsId)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => Ok(result.Value!.ToDeliveryTermsDto()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // POST api/restaurants/{restaurantId}/deliveryTerms

        [RequireRestaurantApiKey]
        [HttpPost]
        public async Task<ActionResult<DeliveryTermsDto>> CreateDeliveryTermsAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromBody] DeliveryTermsForCreateDto dto)
        {
            var deliveryTerms = dto.ToDeliveryTerms();

            var result = await logic.CreateDeliveryTermsAsync(restaurantId, deliveryTerms);

            return result.Status switch
            {
                LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidDeliveryTerms(result.ErrorMessage)),
                LogicStatus.AlreadyExists => Conflict(StatusInfo.DeliveryTermsAlreadyExists(result.ErrorMessage)),
                LogicStatus.NotFound      => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success       => CreatedAtAction(
                                                nameof(GetDeliveryTermsByIdAsync),
                                                new
                                                {
                                                    restaurantId,
                                                    deliveryTermsId = result.Value!.Id
                                                },
                                                result.Value.ToDeliveryTermsDto()),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PUT api/restaurants/{restaurantId}/deliveryTerms/{deliveryTermsId}

        [RequireRestaurantApiKey]
        [HttpPut("{deliveryTermsId:int}")]
        public async Task<ActionResult> UpdateDeliveryTermsAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int deliveryTermsId,
            [FromBody] DeliveryTermsForUpdateDto deliveryTermsDto)
        {
            var deliveryTerms = deliveryTermsDto.ToDeliveryTerms();

            deliveryTerms.Id = deliveryTermsId;
            deliveryTerms.RestaurantId = restaurantId;

            var result = await logic.UpdateDeliveryTermsAsync(
                deliveryTerms,
                restaurantId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidDeliveryTerms(result.ErrorMessage)),
                LogicStatus.Conflict     => Conflict(StatusInfo.InvalidDeliveryTerms(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidDeliveryTermsId(deliveryTermsId)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // DELETE api/restaurants/{restaurantId}/deliveryTerms/{deliveryTermsId}

        [RequireRestaurantApiKey]
        [HttpDelete("{deliveryTermsId:int}")]
        public async Task<ActionResult> DeleteDeliveryTermsAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int deliveryTermsId)
        {
            var result = await logic.DeleteDeliveryTermsAsync(restaurantId, deliveryTermsId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidDeliveryTerms(result.ErrorMessage)),
                LogicStatus.Conflict     => Conflict(StatusInfo.InvalidDeliveryTerms(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidDeliveryTermsId(deliveryTermsId)),
                LogicStatus.Forbidden    => Forbid(),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}