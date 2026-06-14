using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities                        // List<DeliveryTerms> will be sorted ascending by MaxDistanceInKm -> when a client orders, we will iterate over the list and check if the distance is higher than the current element. if so -> next element. If the distance is higher than the highest MaxDistanceInKm -> the restaurant doesn't deliver to that address
{
    public class DeliveryTerms                      // we need to think about how this will be input in the app
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public required decimal DeliveryCosts { get; set; }   // costs for distance <= MaxDistanceInKm -> final cost will be calculated in the app for each order.
        public required decimal MinimumValue { get; set; }
        public required decimal MaxDistanceInKm { get; set; }
    }
}
