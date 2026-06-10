using BITE.Core.Entities;

namespace BITE.Api.Dtos
{
    public class AddressDto
    {
        public int Id { get; set; }
        public required string Country { get; set; }
        public required string Street { get; set; }
        public int Streetnumber { get; set; }
        public required string City { get; set; }
        public int PostalCode { get; set; }
        public required CoordinatesDto Coordinates { get; set; }
    }
}
