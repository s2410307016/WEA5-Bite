using BITE.Core.Entities;

namespace BITE.Core.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }

        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string ApiKeyHash { get; set; }

        public string? Phone { get; set; }
        public required string WebhookUrl { get; set; }
        public string? ImageUrl { get; set; }                           // nullable, because not every restaurant needs to provide an image 

        public required Address Address { get; set; }                   // Address must be required
        public List<OpeningTimes> OpeningTimes { get; set; } = [];
        public List<DeliveryTerms> DeliveryTerms { get; set; } = [];
        public List<Menu> Menus { get; set; } = [];                      // nullability -> restaurant can be created without menu, but will not be visible to customers before it has one
    }
}