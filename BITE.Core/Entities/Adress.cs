using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace BITE.Core.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public required string Country { get; set; }
        public required string Street { get; set; }
        public required int Streetnumber { get; set; }
        public required string City { get; set; }
        public required int PostalCode { get; set; }
        public required Coordinates Coordinates { get; set; }  // not nullable, because we'll calculate them right away
    }   
}
