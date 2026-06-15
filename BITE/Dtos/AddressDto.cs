namespace BITE.Api.Dtos
{
    public class AddressDto
    {
        public int Id { get; set; }
        public required string Country { get; set; }
        public required string Street { get; set; }
        public string StreetNumber { get; set; }
        public required string City { get; set; }
        public string PostalCode { get; set; }
        public required CoordinatesDto Coordinates { get; set; }
    }
}
