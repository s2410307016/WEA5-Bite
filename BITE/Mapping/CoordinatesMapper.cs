using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping;

public static class CoordinatesMapper
{
    public static CoordinatesDto ToCoordinatesDto(this Coordinates coordinates)
    {
        return new CoordinatesDto
        {
            Latitude = coordinates.Latitude,
            Longitude = coordinates.Longitude
        };
    }

    public static Coordinates ToCoordinates(this CoordinatesDto dto)
    {
        return new Coordinates(dto.Latitude, dto.Longitude);
    }
}