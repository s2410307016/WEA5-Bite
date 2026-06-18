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
    [Route("api/restaurants/{restaurantId:int}/orders")]
    public class OrdersController(IOrderLogic logic) : ControllerBase
    {
        private readonly IOrderLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        // GET api/restaurants/{restaurantId}/orders

        [RequireRestaurantApiKey]
        [HttpGet]
        public async Task<ActionResult<List<OrderForRestaurantDto>>> GetAllOrdersAsync(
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

        [RequireRestaurantApiKey]
        [HttpGet("{orderId:int}", Name = "GetOrderByIdAsync")]
        public async Task<ActionResult<OrderForRestaurantDto>> GetOrderByIdAsync(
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

        [HttpGet("/api/orders/status/{token}", Name = "GetOrderByTokenAsync")]
        public async Task<ActionResult<OrderForCustomerDto>> GetOrderByTokenAsync(
            [FromRoute, Required, StringLength(43, MinimumLength = 43)] string token)
        {
            var result = await logic.FindOrderByTokenAsync(token);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidToken()),
                LogicStatus.NotFound     => NotFound(StatusInfo.TokenNotFound()),
                LogicStatus.Success      => Ok(result.Value!.ToOrderForCustomerDto()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // POST api/restaurants/{restaurantId}/orders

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
                                              routeName: "GetOrderByTokenAsync",
                                              routeValues: new
                                              {
                                                  token = result.Value!.CustomerOrderToken
                                              },
                                              value: result.Value!.ToOrderForCustomerDto()),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        // PATCH api/restaurants/{restaurantId}/orders/{orderId}

        [RequireRestaurantApiKey]
        [HttpPatch("{orderId:int}")]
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
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidToken()),
                LogicStatus.NotFound     => NotFound(StatusInfo.TokenNotFound()),
                LogicStatus.Conflict     => Conflict(StatusInfo.InvalidToken()),
                LogicStatus.Success      => NoContent(),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        
        
        [HttpPost("quote")]
        public async Task<ActionResult<OrderForCustomerDto>> CreateQuoteAsync(
                   [FromRoute, Range(1, int.MaxValue)] int restaurantId,
                   [FromBody] OrderForCreateDto dto)
        {
            var order = dto.ToOrder(restaurantId);
            var result = await logic.CreateQuoteAsync(restaurantId, order);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOrder(result.ErrorMessage)),
                LogicStatus.NotFound     => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                //LogicStatus.Success => CreatedAtRoute(
                //                              routeName: "GetOrderByTokenAsync",
                //                              routeValues: new
                //                              {
                //                                  token = result.Value!.CustomerOrderToken
                //                              },
                //                              value: result.Value!.ToOrderForCustomerDto()),
                LogicStatus.Success => Ok(result.Value!.ToOrderForCustomerDto()),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

    }
}
