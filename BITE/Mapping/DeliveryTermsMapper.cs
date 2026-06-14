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

    public static DeliveryTermsForCreateDto ToDeliveryTermsForCreateDto(this DeliveryTermsDto dto)
    {
        return new DeliveryTermsForCreateDto
        {
            DeliveryCosts = dto.DeliveryCosts,
            MinimumValue = dto.MinimumValue,
            MaxDistanceInKm = dto.MaxDistanceInKm
        };
    }

    public static DeliveryTermsForUpdateDto ToDeliveryTermsForUpdateDto(this DeliveryTermsDto dto)
    {
        return new DeliveryTermsForUpdateDto
        {
            DeliveryCosts = dto.DeliveryCosts,
            MinimumValue = dto.MinimumValue,
            MaxDistanceInKm = dto.MaxDistanceInKm
        };
    }
}