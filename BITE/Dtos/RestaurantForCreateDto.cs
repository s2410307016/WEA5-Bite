using BITE.Core.Entities;
using System.Runtime.CompilerServices;

namespace BITE.Api.Dtos
{
    public class RestaurantForCreateDto
    {
        public int OwnerId { get; set; }

        public required string Name { get; set; }
        public string? Phone {  get; set; }
        public string? Email { get; set; }

        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }
        public required IEnumerable<AddressDto> Addresses { get; set; }
        public required IEnumerable<OpeningTimeDto> OpeningTimes { get; set; }
        public IEnumerable<DeliveryTermsDto> DeliveryTerms { get; set; } = [];

        public static Restaurant ToRestaurant(this RestaurantDto dto)
        {
            return new Restaurant
            {
                OwnerId = dto.OwnerId,
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                WebhookUrl = dto.WebhookUrl,
                ImageUrl = dto.ImageUrl,

                Addresses = dto.Addresses
                    .Select(a => a.ToAddress())
                    .ToList(),

                OpeningTimes = dto.OpeningTimes
                    .Select(o => o.ToOpeningTime())
                    .ToList(),


                DeliveryTerms = dto.DeliveryTerms
                    .Select(d => d.ToDeliveryTerms)
                    .ToList()
            };
        }
    }
}
