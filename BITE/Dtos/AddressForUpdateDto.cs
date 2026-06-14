namespace BITE.Api.Dtos
{
    public class AddressForUpdateDto
    {
        public string? Country { get; set; }
        public string? Street { get; set; }
        public int Streetnumber { get; set; }
        public string? City { get; set; }
        public int PostalCode { get; set; }
        public CoordinatesDto? Coordinates { get; set; }
    }
}
