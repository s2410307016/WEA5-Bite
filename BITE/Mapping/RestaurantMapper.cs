using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping;

public static class RestaurantMapper
{
    public static RestaurantDto ToRestaurantDto(this Restaurant restaurant)
    {
        return new RestaurantDto
        {
            Id = restaurant.Id,
            OwnerId = restaurant.OwnerId,
            Name = restaurant.Name,
            Phone = restaurant.Phone,
            Email = restaurant.Email,
            WebhookUrl = restaurant.WebhookUrl,
            ImageUrl = restaurant.ImageUrl,

            Addresses = restaurant.Addresses
                .Select(a => a.ToAddressDto())
                .ToList(),

            OpeningTimes = restaurant.OpeningTimes
                .Select(o => o.ToOpeningTimeDto())
                .ToList(),

            DeliveryTerms = restaurant.DeliveryTerms
                .Select(d => d.ToDeliveryTermsDto())
                .ToList()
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
                .Select(d => d.ToDeliveryTerms())
                .ToList()
        };
    }

    public static void UpdateRestaurant(this RestaurantForUpdateDto dto, Restaurant restaurant)
    {
        restaurant.Name = dto.Name;
        restaurant.Phone = dto.Phone;
        restaurant.Email = dto.Email;
        restaurant.WebhookUrl = dto.WebhookUrl;
        restaurant.ImageUrl = dto.ImageUrl;

        restaurant.Addresses = dto.Addresses
            .Select(a => a.ToAddress())
            .ToList();

        restaurant.OpeningTimes = dto.OpeningTimes
            .Select(o => o.ToOpeningTime())
            .ToList();

        restaurant.DeliveryTerms = dto.DeliveryTerms
            .Select(d => d.ToDeliveryTerms())
            .ToList();
    }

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
                .Select(d => d.ToDeliveryTerms())
                .ToList()
        };
    }
}