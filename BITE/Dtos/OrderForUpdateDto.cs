using BITE.Core.Enums;

namespace BITE.Api.Dtos
{
    public class OrderForUpdateDto
    {
        public required OrderStatus Status { get; set; }
    }
}
