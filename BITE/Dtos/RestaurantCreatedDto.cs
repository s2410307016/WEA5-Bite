namespace BITE.Api.Dtos
{
    public class RestaurantCreatedDto
    {
        public required RestaurantDto Restaurant { get; set; }
        public required string ApiKey { get; set; }
    }
}
