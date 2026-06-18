using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Core.Enums;


namespace BITE.Application.Interfaces
{
    public interface IOrderLogic
    {
        Task<LogicResultGeneric<List<Order>>> FindOrdersByRestaurantIdAsync(int restaurantId);
        Task<LogicResultGeneric<Order>> FindOrderByIdAsync(int restaurantId, int orderId);
        Task<LogicResultGeneric<Order>> FindOrderByTokenAsync(string token);
        Task<LogicResultGeneric<Order>> CreateOrderAsync(int restaurantId, Order order);
        Task<LogicResultGeneric<Order>> CreateQuoteAsync(int restaurantId, Order order);
        Task<LogicResult> UpdateOrderStatusAsync(int restaurantId, int orderId, OrderStatus status);
        Task<LogicResult> UpdateOrderStatusViaTokenAsync(int restaurantId, int orderId, string token);

    }
}
