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

                TotalPrice = 0
            };
        }

        public static OrderDto ToOrderDto(this Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                OrderStatus = order.OrderStatus,
                TotalPrice = order.TotalPrice,
                Phone = order.Phone,
                Email = order.Email,
                Note = order.Note,
                DeliveryAddress = order.DeliveryAddress?.ToDeliveryAddressSnapshotDto()
                    ?? throw new InvalidOperationException("Order delivery address was not loaded."),
                RestaurantId = order.RestaurantId,
                Items = order.Items.ToOrderItemDtoList(),
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus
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

        public static List<OrderDto> ToOrderDtoList(this IEnumerable<Order> orders)
        {
            return  orders.Select(o => o.ToOrderDto()).ToList();
        }

        public static List<OrderItemDto> ToOrderItemDtoList(this IEnumerable<OrderItem> orderItems)
        {
            return orderItems.Select(i => i.ToOrderItemDto()).ToList();
        }

        public static List<OrderItem> ToOrderItemList(this IEnumerable<OrderItemForCreateDto> dtos, int orderId)
        {
            return dtos.Select(d => d.ToOrderItem(orderId)).ToList();
        }
    }
}
