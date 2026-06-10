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
            Streetnumber = address.Streetnumber,
            City = address.City,
            PostalCode = address.PostalCode,
            Coordinates = address.Coordinates.ToCoordinatesDto()
        };
    }

    public static Address ToAddress(this AddressDto dto)
    {
        return new Address
        {
            Id = dto.Id,
            Country = dto.Country,
            Street = dto.Street,
            Streetnumber = dto.Streetnumber,
            City = dto.City,
            PostalCode = dto.PostalCode,
            Coordinates = dto.Coordinates.ToCoordinates()
        };
    }
}