using BITE.Core.Entities;
using BITE.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    public interface IOrderDaoAsync
    {
        Task<List<Order>> FindByRestaurantIdAsync(int restaurantId);
        Task<Order?> FindByIdAsync(int restaurantId, int orderId);
        Task<Order?> FindByTokenAsync(string token);
        Task<Order> CreateAsync(Order order);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus);
        Task<bool> UpdateOrderStatusViaTokenAsync(int orderId, OrderStatus targetStatus, IEnumerable<OrderStatusToken> tokenList);



        //Task<IEnumerable<Order>> FindAllAsync();
        //Task<IEnumerable<Order>> FindByOrderStatusAsync(OrderStatus orderStatus);
        //Task<IEnumerable<Order>> FindByOrderStatusAsyncWithItemsAsync(OrderStatus orderStatus);
        //Task<IEnumerable<Order>> FindByRestaurantIdAndOrderStatusWithItemsAsync(int restaurantId, OrderStatus orderStatus);
        //Task<bool> UpdatePaymentStatusAsync(int orderId, PaymentStatus paymentStatus);
        //Task<bool> DeleteAsync(int id);
    }
}
