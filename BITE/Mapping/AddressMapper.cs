using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping;

public static class AddressMapper
{
    public static AddressDto ToAddressDto(this Address address)
    {
        return new AddressDto
        {
            Id = address.Id,
            Country = address.Country,
            Street = address.Street,
            StreetNumber = address.StreetNumber,
            City = address.City,
            PostalCode = address.PostalCode,
            Coordinates = address.Coordinates.ToCoordinatesDto()
        };
    }

    public static Address ToAddress(this AddressForCreateDto dto)
    {
        return new Address
        {
            Country = dto.Country,
            Street = dto.Street,
            StreetNumber = dto.StreetNumber,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Coordinates = dto.Coordinates.ToCoordinates()
        };
    }

    public static Address ToAddress(this AddressForUpdateDto dto)
    {
        return new Address
        {
            Country = dto.Country,
            Street = dto.Street,
            StreetNumber = dto.StreetNumber,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Coordinates = dto.Coordinates.ToCoordinates()
        };
    }

    public static DeliveryAddress ToDeliveryAddress(
                                            this DeliveryAddressForCreateDto dto,
                                            int orderId)
    {
        return new DeliveryAddress
        {
            OrderId = orderId,
            Street = dto.Street,
            StreetNumber = dto.StreetNumber,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Country = dto.Country,
            Coordinates = dto.Coordinates.ToCoordinates()
        };
    }

    public static DeliveryAddressDto ToDeliveryAddressDto(
    this DeliveryAddress address)
    {
        return new DeliveryAddressDto
        {
            Street = address.Street,
            StreetNumber = address.StreetNumber,
            City = address.City,
            PostalCode = address.PostalCode,
            Country = address.Country,
            Coordinates = address.Coordinates.ToCoordinatesDto()
        };
    }
}