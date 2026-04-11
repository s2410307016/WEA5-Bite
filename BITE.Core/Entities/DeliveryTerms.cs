using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class DeliveryTerms                      // we need to think about how this will be input in the app
    {                                               // I think we need a Dictionary that holds distance in km (key) and price (value) -> This way, we can provide the restaurant with more flexibility when entering the data.
        public double DeliveryCosts { get; set; }   // this should be calculated in the app for each order.

        public double MinimumValue { get; set; }

        public double DistanceInKm { get; set; }
    }
}
