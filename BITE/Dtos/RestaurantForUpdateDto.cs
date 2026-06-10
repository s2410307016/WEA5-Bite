namespace BITE.Api.Dtos
{
    public class RestaurantForUpdateDto
    {
        public required string Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }

        public required IEnumerable<AddressDto> Addresses { get; set; }
        public required IEnumerable<OpeningTimeDto> OpeningTimes { get; set; }
        public IEnumerable<DeliveryTermsDto> DeliveryTerms { get; set; } = [];
    }
}