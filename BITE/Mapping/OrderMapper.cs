using BITE.Api.Dtos;
using BITE.Core.Entities;
using BITE.Core.Enums;

namespace BITE.Api.Mapping
{
    public static class OrderMapper
    {
        public static Order ToOrder(this OrderForCreateDto dto, int restaurantId)
        {
            return new Order
            {
                Phone = dto.Phone,
                Email = dto.Email,
                Note = dto.Note,

                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = PaymentStatus.Pending,

                OrderStatus = OrderStatus.Pending,
                OrderDate = DateTime.UtcNow,

                RestaurantId = restaurantId,

                DeliveryAddress = dto.DeliveryAddress.ToDeliveryAddressSnapshot(orderId: 0),
                Items = dto.Items.ToOrderItemList(orderId: 0),

                TotalPrice = 0,
                OrderStatusTokens = [],
                CustomerOrderToken =""
            };
        }

        public static OrderForCustomerDto ToOrderForCustomerDto(this Order order)
        {
            return new OrderForCustomerDto
            {
                RestaurantId = order.RestaurantId,
                OrderStatus = order.OrderStatus,
                TotalPrice = order.TotalPrice,
                OrderDate = order.OrderDate,
                Phone = order.Phone,
                Email = order.Email,
                Note = order.Note,
                DeliveryAddress = order.DeliveryAddress?.ToDeliveryAddressSnapshotDto()
                    ?? throw new InvalidOperationException("Order delivery address was not loaded."),
                Items = order.Items.ToOrderItemDtoList(),
                CustomerOrderToken = order.CustomerOrderToken
            };
        }

        public static OrderForRestaurantDto ToOrderForRestaurantDto(this Order order)
        {
            return new OrderForRestaurantDto
            {
                OrderStatus = order.OrderStatus,
                TotalPrice = order.TotalPrice,
                OrderDate = order.OrderDate,
                Phone = order.Phone,
                Email = order.Email,
                Note = order.Note,
                DeliveryAddress = order.DeliveryAddress?.ToDeliveryAddressSnapshotDto()
                    ?? throw new InvalidOperationException("Order delivery address was not loaded."),
                Items = order.Items.ToOrderItemDtoList(),
                OrderStatusTokens = order.OrderStatusTokens.ToOrderStatusTokenForRestaurantDtoList()
            };
        }

        public static OrderItem ToOrderItem(this OrderItemForCreateDto dto, int orderId)
        {
            return new OrderItem
            {
                OrderId = orderId,
                MenuItemId = dto.MenuItemId,
                Name = "",
                Description = null,
                Quantity = dto.Quantity,
                Price = 0m
            };
        }

        public static OrderItemDto ToOrderItemDto(this OrderItem orderItem)
        {
            return new OrderItemDto
            {
                MenuItemId = orderItem.MenuItemId,
                Name = orderItem.Name,
                Description = orderItem.Description,
                Quantity = orderItem.Quantity,
                Price = orderItem.Price
            };
        }

        // BATCH OPERATION ONLY FOR RESTAURANT. CLIENT WON'T BE ABLE TO ACCESS GETALL ENDPOINT
        public static List<OrderForRestaurantDto> ToOrderForRestaurantDtoList(this IEnumerable<Order> orders)
        {
            return  orders.Select(o => o.ToOrderForRestaurantDto()).ToList();
        }

        public static List<OrderItemDto> ToOrderItemDtoList(this IEnumerable<OrderItem> orderItems)
        {
            return orderItems.Select(i => i.ToOrderItemDto()).ToList();
        }

        public static List<OrderItem> ToOrderItemList(this IEnumerable<OrderItemForCreateDto> dtos, int orderId)
        {
            return dtos.Select(d => d.ToOrderItem(orderId)).ToList();
        }

        public static OrderStatusTokenForRestaurantDto ToOrderStatusTokenForRestaurantDto(
            this OrderStatusToken token)
        {
            return new OrderStatusTokenForRestaurantDto
            {
                TargetStatus = token.TargetStatus,
                Token = token.Token
            };
        }

        public static List<OrderStatusTokenForRestaurantDto> ToOrderStatusTokenForRestaurantDtoList(
            this IEnumerable<OrderStatusToken> tokens)
        {
            return tokens.Select(t => t.ToOrderStatusTokenForRestaurantDto()).ToList();
        }
    }
}
