using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Coordinates
    {
        public double Latitude { get; }
        public double Longitude { get; }

        public Coordinates(double latitude, double longitude)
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