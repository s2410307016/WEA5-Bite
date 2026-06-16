using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace BITE.Application.Services
{
    public class OrderLogic(IOrderDaoAsync orderDao, IMenuItemDaoAsync menuItemDao) : IOrderLogic
    {
        public async Task<LogicResultGeneric<IEnumerable<Order>>> FindOrdersByRestaurantIdAsync(int restaurantId)
        {
            return await orderDao.FindByRestaurantIdAsync(restaurantId);
        }

        public async Task<LogicResultGeneric<Order>> FindOrderByIdAsync(int restaurantId, int orderId)
        {
            var order = await orderDao.FindByIdAsync(restaurantId, orderId);

            if (order is null || order.RestaurantId != restaurantId)
            {
                return LogicResultGeneric<Order>.NotFound($"Order with id {orderId} does not exist for restaurant with ID {restaurantId}.");
            }

            return LogicResultGeneric<Order>.Success(order);
        }

        public async Task<LogicResultGeneric<Order>> CreateOrderAsync(int restaurantId, Order order)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (order is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Order is required.");
            }

            if (order.Items.Count == 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("At least one order item is required.");
            }
            
            if (order.Items.Any(i => i.MenuItemId is null || i.MenuItemId <= 0))
            {
                return LogicResultGeneric<Order>.InvalidInput(
                    "Menu item ID must be greater than zero.");
            }

            if (order.Items.Any(i => i.Quantity <= 0))
            {
                return LogicResultGeneric<Order>.InvalidInput("Quantity must be greater than zero.");
            }

            var requestedItemIds = order.Items.Select(i => i.MenuItemId!.Value).Distinct().ToHashSet();

            var menuItems = await menuItemDao.FindByIdsAsync(restaurantId, requestedItemIds);
            var foundMenuItemIds = menuItems.Select(m => m.Id).ToHashSet();

            if (!requestedItemIds.SetEquals(foundMenuItemIds))
            {
                return LogicResultGeneric<Order>.InvalidInput("One or more menu items are invalid.");
            }

            var menuItemsById = menuItems.ToDictionary(m => m.Id);

            foreach (var item in order.Items)
            {
                var menuItem = menuItemsById[item.MenuItemId!.Value];
                item.Price = menuItem.Price;
                item.Name = menuItem.Name;
                item.Description = menuItem.Description;
            }

            order.RestaurantId = restaurantId;
            order.TotalPrice = order.Items.Sum(i => i.Price * i.Quantity);


            var createdOrder = await orderDao.CreateAsync(order);

            return LogicResultGeneric<Order>.Success(createdOrder);
        }

        public async Task<LogicResult> UpdateOrderStatusAsync(int restaurantId, int orderId, OrderStatus status)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), status))
            {
                return LogicResult.InvalidInput("Invalid order status.");
            }

            var updated = await orderDao.UpdateStatusAsync(orderId, status);

            if (!updated)
            {
                return LogicResult.NotFound("Order does not exist.");
            }

            return LogicResult.Success();
        }
    
    
    
    
    }
}
