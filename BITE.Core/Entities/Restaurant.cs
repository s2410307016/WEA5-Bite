namespace BITE.Core.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }                                // we accept only one user per Restaurant
        public required string Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public List<Address> Addresses { get; set; } = [];              // Address must be required, but we want to have more Addresses for 1 Restaurant, we need to validate that in Code
        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }                           // nullable, because not every restaurant needs to provide an image 
        public List<OpeningTime> OpeningTimes { get; set; } = [];
        public List<DeliveryTerms>? DeliveryTerms { get; set; }         // for now we keep this as nullable (may be changed in the future) we don't know why nullability would be important right now
        public List<Menu> Menus { get; set; } = [];                      // nullability -> restaurant can be created without menu, but will not be visible to customers before it has one
    }
}
