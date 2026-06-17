using BITE.Api.Dtos;
using BITE.Api.Filters;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/orders")]
    public class OrdersController(IOrderLogic logic) : ControllerBase
    {
        private readonly IOrderLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET api/restaurants/{restaurantId}/orders

        [HttpGet]
        public async Task<ActionResult<List<OrderForCustomerDto>>> GetAllOrdersAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId)
        {
            var result = await logic.FindOrdersByRestaurantIdAsync(restaurantId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success      => Ok(result.Value!.ToOrderForRestaurantDtoList()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // GET api/restaurants/{restaurantId}/orders/{orderId}

        [HttpGet("{orderId:int}", Name = "GetOrderByIdAsync")]
        public async Task<ActionResult<OrderForCustomerDto>> GetOrderByIdAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int orderId)
        {
            var result = await logic.FindOrderByIdAsync(restaurantId, orderId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidMenuId(orderId)),
                LogicStatus.Success      => Ok(result.Value!.ToOrderForRestaurantDto()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // POST api/restaurants/{restaurantId}/orders/{orderId}

        [HttpPost]
        public async Task<ActionResult<OrderForCustomerDto>> CreateOrderAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromBody] OrderForCreateDto dto)
        {
            var order = dto.ToOrder(restaurantId);
            var result = await logic.CreateOrderAsync(restaurantId, order);

            return result.Status switch
            {
                LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidOrder(result.ErrorMessage)),
                LogicStatus.NotFound      => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success       => CreatedAtRoute(
                                              routeName: "GetOrderByIdAsync",
                                              routeValues: new
                                              {
                                                  restaurantId,
                                                  orderId = result.Value!.Id
                                              },
                                              value: result.Value!.ToOrderForRestaurantDto()),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PATCH api/restaurants/{restaurantId}/orders/{orderId}

        [RequireRestaurantApiKey]
        [HttpPatch]
        [Route("{orderId:int}")]
        public async Task<ActionResult> UpdateOrderStatusAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int orderId,
            [FromBody] OrderStatusForUpdateDto dto)
        {
            var result = await logic.UpdateOrderStatusAsync(restaurantId, orderId, dto.OrderStatus);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOrderStatus(dto.OrderStatus.ToString())),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        // PATCH api/restaurants/{restaurantId}/orders/{orderId}/{token}

        [HttpPatch]
        [Route("{orderId:int}/{token}")]
        public async Task<ActionResult> UpdateOrderStatusViaTokenAsync(
            [FromRoute, Range(1, int.MaxValue)] int restaurantId,
            [FromRoute, Range(1, int.MaxValue)] int orderId,
            [FromRoute, Required, StringLength(43, MinimumLength = 43)] string token)
        {
            var result = await logic.UpdateOrderStatusViaTokenAsync(restaurantId, orderId, token);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOrderStatus(token)),
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success => NoContent(),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
