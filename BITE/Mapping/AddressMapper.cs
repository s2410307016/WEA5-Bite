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

    public static DeliveryAddressSnapshot ToDeliveryAddressSnapshot(
                                            this DeliveryAddressSnapshotForCreateDto dto,
                                            int orderId)
    {
        return new DeliveryAddressSnapshot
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

    public static DeliveryAddressSnapshotDto ToDeliveryAddressSnapshotDto(
    this DeliveryAddressSnapshot address)
    {
        return new DeliveryAddressSnapshotDto
        {
            Id = address.Id,
            Street = address.Street,
            StreetNumber = address.StreetNumber,
            City = address.City,
            PostalCode = address.PostalCode,
            Country = address.Country,
            Coordinates = address.Coordinates.ToCoordinatesDto()
        };
    }
}