namespace BITE.Api.Dtos
{
    public class DeliveryAddressSnapshotDto
    {
        public int Id { get; set; }
        public required string Street { get; set; }
        public required string StreetNumber { get; set; }
        public required string City { get; set; }
        public required string PostalCode { get; set; }
        public required string Country { get; set; }
        public required CoordinatesDto Coordinates { get; set; }
    }
}
