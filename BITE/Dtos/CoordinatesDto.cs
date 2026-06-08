using System.ComponentModel.DataAnnotations;

namespace BITE.Api.Dtos
{
    public class CoordinatesDto
    {
        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Range(-180, 180)]
        public decimal Longitude { get; set; }
    }
}
