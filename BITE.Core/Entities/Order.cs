using BITE.Core.Enums;

namespace BITE.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }             // idea: create Id like so: YYYYMMDD-ID -> to never cross number value boundaries
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public decimal TotalPrice { get; set; }  // will be calculated from MenuItem-Price * Quantity
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public string? Note { get; set; }
        public DeliveryAddress? DeliveryAddress { get; set; }
        public required int RestaurantId { get; set; }
        public required List<OrderItem> Items { get; set; }
        public required List<OrderStatusToken> OrderStatusTokens { get; set; }
        public required string CustomerOrderToken { get; set; }
    }
}