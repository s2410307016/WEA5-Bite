using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos;

public class RestaurantSearchDto
{
    [Required]
    public required CoordinatesDto Coordinates { get; set; }
    public bool OnlyOpen { get; set; }

    [Range(1, 100)]
    public int? Limit { get; set; }
}
