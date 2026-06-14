using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class DeliveryAddressSnapshot // Address stays same, even when an Address gets changed - no Ado needed we Map it in Orders
    {
        public int Id { get; set; }
        public required string Street { get; set; }
        public required string StreetNumber { get; set; }
        public required string City { get; set; }
        public required string PostalCode { get; set; }
        public required string Country { get; set; }
        public required Coordinates Coordinates { get; set; }
    }
}
