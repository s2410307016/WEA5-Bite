using BITE.Api.Dtos;
using BITE.Api.Mapping;
using BITE.Api.Status;
using BITE.Application.Enums;
using BITE.Application.Interfaces;
using BITE.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace BITE.Api.Controllers
{
    [ApiController]
    [Route("api/restaurants/{restaurantId:int}/orders")]
    public class OrdersController(IOrderLogic logic) : ControllerBase
    {
        private readonly IOrderLogic logic = logic
            ?? throw new ArgumentNullException(nameof(logic));

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAllOrdersAsync([FromRoute] int restaurantId)
        {
            var result = await logic.FindOrdersByRestaurantIdAsync(restaurantId);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.Success      => Ok(result.Value!.ToOrderDtoList()),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [HttpGet("{orderId:int}", Name = "GetOrderByIdAsync")]
        public async Task<ActionResult<OrderDto>> GetOrderByIdAsync([FromRoute] int restaurantId,
                                                                    [FromRoute] int orderId)
        {
            var result = await logic.FindOrderByIdAsync(restaurantId, orderId);

            return result.Status switch
            {
                LogicStatus.NotFound => NotFound(StatusInfo.InvalidMenuId(orderId)),
                LogicStatus.Success  => Ok(result.Value!.ToOrderDto()),
                                   _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrderAsync([FromRoute] int restaurantId,
                                                                   [FromBody] OrderForCreateDto dto)
        {
            var order = dto.ToOrder(restaurantId);
            var result = await logic.CreateOrderAsync(restaurantId, order);

            return result.Status switch
            {
                LogicStatus.NotFound      => NotFound(StatusInfo.InvalidRestaurantId(restaurantId)),
                LogicStatus.InvalidInput  => BadRequest(StatusInfo.InvalidOrder(result.ErrorMessage)),
                LogicStatus.Success       => CreatedAtRoute(
                                              routeName: "GetOrderByIdAsync",
                                              routeValues: new
                                              {
                                                  restaurantId,
                                                  orderId = result.Value!.Id
                                              },
                                              value: result.Value!.ToOrderDto()),
                                        _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [HttpPatch]
        [Route("{orderId:int}")]
        public async Task<ActionResult> UpdateOrderStatusAsync([FromRoute] int restaurantId,
                                                               [FromRoute] int orderId,
                                                               [FromBody] OrderStatusForUpdateDto dto)
        {
            var result = await logic.UpdateOrderStatusAsync(restaurantId, orderId, dto.Status);

            return result.Status switch
            {
                LogicStatus.InvalidInput => BadRequest(StatusInfo.InvalidOrderStatus(dto.Status.ToString())),
                LogicStatus.Success      => NoContent(),
                                       _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
