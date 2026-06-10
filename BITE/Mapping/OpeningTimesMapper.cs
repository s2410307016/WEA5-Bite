using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping;

public static class OpeningTimeMapper
{
    public static OpeningTimeDto ToOpeningTimeDto(this OpeningTime openingTime)
    {
        return new OpeningTimeDto
        {
            Id = openingTime.Id,
            DayOfWeek = openingTime.DayOfWeek,
            Date = openingTime.Date,
            Open = openingTime.Open,
            Close = openingTime.Close,
            IsClosed = openingTime.IsClosed
        };
    }

    public static OpeningTime ToOpeningTime(this OpeningTimeDto dto)
    {
        return new OpeningTime
        {
            Id = dto.Id,
            DayOfWeek = dto.DayOfWeek,
            Date = dto.Date,
            Open = dto.Open,
            Close = dto.Close,
            IsClosed = dto.IsClosed
        };
    }
}