namespace BITE.Api.Dtos
{
    public class DeliveryTermsForUpdateDto
    {
        public decimal DeliveryCosts { get; set; }
        public decimal MinimumValue { get; set; }
        public decimal MaxDistanceInKm { get; set; }
    }
}
