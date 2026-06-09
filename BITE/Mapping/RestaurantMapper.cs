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

            DeliveryTerms = restaurant.DeliveryTerms?
                .Select(d => d.ToDeliveryTermsDto())
                .ToList()
        };
    }

    public static IEnumerable<RestaurantDto> ToRestaurantDtoEnumeration(
        this IEnumerable<Restaurant> restaurants)
    {
        return restaurants.Select(r => r.ToRestaurantDto());
    }

    public static AddressDto ToAddressDto(this Address address)
    {
        return new AddressDto
        {
            Id = address.Id,
            Country = address.Country,
            Street = address.Street,
            Streetnumber = address.Streetnumber,
            City = address.City,
            PostalCode = address.PostalCode,
            Coordinates = new CoordinatesDto
            {
                Latitude = address.Coordinates.Latitude,
                Longitude = address.Coordinates.Longitude
            }
        };
    }

    public static OpeningTimeDto ToOpeningTimeDto(this OpeningTime openingTime)
    {
        return new OpeningTimeDto
        {
            Id = openingTime.Id,
            DayOfWeek = openingTime.DayOfWeek,
            Open = openingTime.Open,
            Close = openingTime.Close,
            Date = openingTime.Date,
            IsClosed = openingTime.IsClosed
        };
    }

    public static DeliveryTermsDto ToDeliveryTermsDto(this DeliveryTerms deliveryTerms)
    {
        return new DeliveryTermsDto
        {
            Id = deliveryTerms.Id,
            DeliveryCosts = deliveryTerms.DeliveryCosts,
            MinimumValue = deliveryTerms.MinimumValue,
            MaxDistanceInKm = deliveryTerms.MaxDistanceInKm
        };
    }
}