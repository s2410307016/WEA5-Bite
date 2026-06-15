using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping;

public static class OpeningTimeMapper
{
    public static OpeningTimes ToOpeningTimes(this OpeningTimesForCreateDto dto)
    {
        return new OpeningTimes
        {
            DayOfWeek = dto.DayOfWeek,
            Date = dto.Date,
            Open = dto.Open,
            Close = dto.Close,
            IsClosed = dto.IsClosed
        };
    }

    public static OpeningTimes ToOpeningTimes(this OpeningTimesForUpdateDto dto)
    {
        return new OpeningTimes
        {
            DayOfWeek = dto.DayOfWeek,
            Date = dto.Date,
            Open = dto.Open,
            Close = dto.Close,
            IsClosed = dto.IsClosed
        };
    }

    public static OpeningTimesDto ToOpeningTimesDto(this OpeningTimes openingTimes)
    {
        return new OpeningTimesDto
        {
            Id = openingTimes.Id,
            RestaurantId = openingTimes.RestaurantId,
            DayOfWeek = openingTimes.DayOfWeek,
            Date = openingTimes.Date,
            Open = openingTimes.Open,
            Close = openingTimes.Close,
            IsClosed = openingTimes.IsClosed
        };
    }
    
    public static List<OpeningTimes> ToOpeningTimesEnumeration(this IEnumerable<OpeningTimesForCreateDto> dtos)
    {
        return dtos.Select(d => d.ToOpeningTimes()).ToList();
    }
    
    public static List<OpeningTimes> ToOpeningTimesEnumeration(this IEnumerable<OpeningTimesForUpdateDto> dtos)
    {
        return dtos.Select(d => d.ToOpeningTimes()).ToList();
    }
    
    public static List<OpeningTimesDto> ToOpeningTimesDtoEnumeration(this IEnumerable<OpeningTimes> dtos)
    {
        return dtos.Select(d => d.ToOpeningTimesDto()).ToList();
    }
}