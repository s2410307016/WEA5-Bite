using BITE.Core.Enums;

namespace BITE.Api.Dtos
{
    public class OrderForCustomerDto
    {
        public required int RestaurantId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public decimal TotalPrice { get; set; }  // will be calculated from MenuItem-Price * Quantity
        public DateTime OrderDate { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public string? Note { get; set; }
        public required DeliveryAddressSnapshotDto DeliveryAddress { get; set; }
        public required List<OrderItemDto> Items { get; set; }
        public required string CustomerOrderToken { get; set; }
    }
}
