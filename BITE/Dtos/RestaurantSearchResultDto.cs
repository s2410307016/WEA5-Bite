namespace BITE.Api.Dtos;

public class RestaurantSearchResultDto : RestaurantDto
{
    public decimal DistanceInKm { get; set; }
    public bool IsOpen { get; set; }
}
