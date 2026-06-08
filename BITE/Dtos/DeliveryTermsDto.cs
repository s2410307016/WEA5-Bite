namespace BITE.Api.Dtos
{
    public class DeliveryTermsDto
    {
        public int Id { get; set; }
        public decimal DeliveryCosts { get; set; }
        public decimal MinimumValue { get; set; }
        public decimal MaxDistanceInKm { get; set; }
    }
}
