using BITE.Core.Entities;
using BITE.Core.Enums;

namespace BITE.Api.Dtos
{
    public class OrderForRestaurantDto
    {
        public int Id { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public decimal TotalPrice { get; set; }  // will be calculated from MenuItem-Price * Quantity
        public DateTime OrderDate { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public string? Note { get; set; }
        public required DeliveryAddressDto DeliveryAddress { get; set; }
        public required List<OrderItemDto> Items { get; set; }
        public required List<OrderStatusTokenForRestaurantDto> OrderStatusTokens { get; set; }
    }
}
