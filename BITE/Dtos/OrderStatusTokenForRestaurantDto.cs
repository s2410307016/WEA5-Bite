using BITE.Core.Enums;

namespace BITE.Api.Dtos
{
    public class OrderStatusTokenForRestaurantDto
    {
        public OrderStatus TargetStatus { get; set; }
        public string Token { get; set; } = null!;
    }
}
