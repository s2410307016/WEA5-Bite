namespace BITE.Core.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        //public required Address Address { get; set; }               //added Address object

        //public required string WebhookUrl { get; set; }             //set to required and removed nullability -> otherwise no order possible

        //public string? ImageUrl { get; set; }

        //public List<OpeningTime> OpeningTimes { get; set; } = new List<OpeningTime>();

        //public required DeliveryTerms DeliveryTerms { get; set; }   // added DeliveryTerms object
        /*I thought this could also be a list of DeliveryTerms where each Element is one
         * Distance/Price pair, but then we'd need an extra member field in restaurant
         * for the minimum value -> better keep ONE DeliveryTerms object that contains
         * a Collection of terms*/

        //public required Menu Menu { get; set; }                     //added Menu object

    }
}
