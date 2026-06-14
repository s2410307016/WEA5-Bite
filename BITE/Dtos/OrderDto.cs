using BITE.Core.Entities;
using BITE.Core.Enums;

namespace BITE.Api.Dtos
{
    public class OrderDto
    {
        public int Id { get; set; }             // idea: create Id like so: YYYYMMDD-ID -> to never cross number value boundaries
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; }  // will be calculated from MenuItem-Price * Quantity
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public string? Note { get; set; }
        public required DeliveryAddressSnapshot DeliveryAddress { get; set; }
        public required int RestaurantId { get; set; }
        public required int CustomerId { get; set; }
        public required List<OrderItem> Items { get; set; }
        public PaymentMethod PaymentMethod { get; set; }    // we are unsure, if we need to take care of payment as well
        public PaymentStatus PaymentStatus { get; set; }
    }
}
