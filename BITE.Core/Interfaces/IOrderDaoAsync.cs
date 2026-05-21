using BITE.Core.Entities;
using BITE.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Interfaces
{
    public interface IOrderDaoAsync
    {
        Task<Order> CreateAsync(Order order);
        Task<IEnumerable<Order>> FindAllAsync();
        Task<Order?> FindByIdAsync(int id);
        Task<IEnumerable<Order>> FindByRestaurantIdAsync(int restaurantId);
        Task<IEnumerable<Order>> FindByCustomerIdAsync(int customerId);
        Task<IEnumerable<Order>> FindByStatusAsync(OrderStatus status);
        Task<IEnumerable<Order>> FindByStatusAsyncWithItemsAsync(OrderStatus status);
        Task<IEnumerable<Order>> FindByRestaurantIdAndStatusWithItemsAsync(int restaurantId, OrderStatus status);
        Task<bool> UpdateStatusAsync(int orderId, OrderStatus status);
        Task<bool> UpdatePaymentStatusAsync(int orderId, PaymentStatus paymentStatus);
        Task<bool> DeleteAsync(int id);
    }
}
