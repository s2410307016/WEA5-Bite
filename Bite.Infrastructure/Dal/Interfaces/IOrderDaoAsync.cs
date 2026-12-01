using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Interfaces
{
    public interface IOrderDaoAsync
    {
        Task<IReadOnlyList<OrderStatisticsEntry>> FindStatisticsAsync(
            int restaurantId, DateTime fromUtc, DateTime toUtcExclusive);
        Task<List<Order>> FindByRestaurantIdAsync(int restaurantId);
        Task<Order?> FindByIdAsync(int restaurantId, int orderId);
        Task<Order?> FindByTokenAsync(string token);
        Task<Order> CreateAsync(Restaurant restaurant, Order order);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus);
        Task<bool> UpdateOrderStatusViaTokenAsync(int orderId, OrderStatus targetStatus, IEnumerable<OrderStatusToken> tokenList);
    }
}
