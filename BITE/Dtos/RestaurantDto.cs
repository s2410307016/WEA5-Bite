namespace BITE.Api.Dtos
{
    public class RestaurantDto
    {
        public int Id { get; set; }

        public required string Name { get; set; }
        public string? Phone { get; set; }
        public required string Email { get; set; }
        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }
        public required AddressDto Address { get; set; }
    }
}
