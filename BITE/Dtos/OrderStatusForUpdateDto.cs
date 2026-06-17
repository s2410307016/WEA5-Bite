using BITE.Core.Enums;

namespace BITE.Api.Dtos
{
    public class OrderStatusForUpdateDto
    {
        public required OrderStatus OrderStatus { get; set; }
    }
}
