using BITE.Core.Entities;
using System.Runtime.CompilerServices;

namespace BITE.Api.Dtos
{
    public class RestaurantForCreateDto
    {
        public required string Name { get; set; }
        public string? Phone {  get; set; }
        public required string Email { get; set; }
        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }
        public required AddressForCreateDto Address { get; set; }
    }
}
