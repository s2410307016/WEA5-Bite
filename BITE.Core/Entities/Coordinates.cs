using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Coordinates
    {
        public double Latitude { get; set; }    // add bounds at +/- 90°

        public double Longitude { get; set; }    // add bounds at +/- 180°
    }
}
