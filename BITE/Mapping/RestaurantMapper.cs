using BITE.Api.Dtos;
using BITE.Core.Entities;
using BITE.Application.Results;

namespace BITE.Api.Mapping;

public static class RestaurantMapper
{
    public static RestaurantSearchResultDto ToRestaurantSearchResultDto(this RestaurantSearchResult result)
    {
        var restaurant = result.Restaurant;
        return new RestaurantSearchResultDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Phone = restaurant.Phone,
            Email = restaurant.Email,
            WebhookUrl = restaurant.WebhookUrl,
            ImageUrl = restaurant.ImageUrl,
            Address = restaurant.Address.ToAddressDto(),
            DistanceInKm = result.DistanceInKm,
            IsOpen = result.IsOpen
        };
    }

    public static RestaurantDto ToRestaurantDto(this Restaurant restaurant)
    {
        return new RestaurantDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Phone = restaurant.Phone,
            Email = restaurant.Email,
            WebhookUrl = restaurant.WebhookUrl,
            ImageUrl = restaurant.ImageUrl,

            Address = restaurant.Address.ToAddressDto()
        };
    }

    public static IEnumerable<RestaurantDto> ToRestaurantDtoEnumeration(
        this IEnumerable<Restaurant> restaurants)
    {
        return restaurants.Select(r => r.ToRestaurantDto());
    }

    public static Restaurant ToRestaurant(this RestaurantForCreateDto dto)
    {
        return new Restaurant
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            WebhookUrl = dto.WebhookUrl,
            ImageUrl = dto.ImageUrl,

            Address = dto.Address.ToAddress(),

            // wird in der Logik gesetzt
            ApiKeyHash = string.Empty
        };
    }

    public static void UpdateRestaurant(this RestaurantForUpdateDto dto, Restaurant restaurant)
    {
        restaurant.Name = dto.Name;
        restaurant.Phone = dto.Phone;
        restaurant.Email = dto.Email;
        restaurant.WebhookUrl = dto.WebhookUrl;
        restaurant.ImageUrl = dto.ImageUrl;

        restaurant.Address = dto.Address.ToAddress();
    }
}
