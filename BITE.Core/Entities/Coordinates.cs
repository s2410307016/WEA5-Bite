using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Coordinates
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public Coordinates(decimal latitude, decimal longitude)
        {
            if (latitude < -90 || latitude > 90)
                throw new ArgumentOutOfRangeException(nameof(latitude)); // add bounds at +/- 90°

            if (longitude < -180 || longitude > 180)
                throw new ArgumentOutOfRangeException(nameof(longitude)); // add bounds at +/- 180°

            Latitude = latitude;
            Longitude = longitude;
        }
    }
}