namespace BITE.Api.Dtos
{
    public class RestaurantForUpdateDto
    {
        public required string Name { get; set; }
        public string? Phone { get; set; }
        public required string Email { get; set; }
        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }
        public required AddressForUpdateDto Address { get; set; }
    }
}