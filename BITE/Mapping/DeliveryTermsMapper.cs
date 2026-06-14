using BITE.Api.Dtos;
using BITE.Core.Entities;

namespace BITE.Api.Mapping;

public static class DeliveryTermsMapper
{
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

    public static DeliveryTerms ToDeliveryTerms(this DeliveryTermsForCreateDto dto)
    {
        return new DeliveryTerms
        {
            DeliveryCosts = dto.DeliveryCosts,
            MinimumValue = dto.MinimumValue,
            MaxDistanceInKm = dto.MaxDistanceInKm
        };
    }

    public static DeliveryTerms ToDeliveryTerms(this DeliveryTermsForUpdateDto dto)
    {
        return new DeliveryTerms
        {
            DeliveryCosts = dto.DeliveryCosts,
            MinimumValue = dto.MinimumValue,
            MaxDistanceInKm = dto.MaxDistanceInKm
        };
    }

    public static IEnumerable<DeliveryTermsDto> ToDeliveryTermsDtoEnumeration(
    this IEnumerable<DeliveryTerms> deliveryTerms)
    {
        return deliveryTerms.Select(r => r.ToDeliveryTermsDto());
    }
}