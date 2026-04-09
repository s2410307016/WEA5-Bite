using BITE.Core.Entities;

namespace BITE.Core
{
    public class Restaurant
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public string? WebhookUrl { get; set; }

        public string? ImageUrl { get; set; }

        public List<OpeningTime> OpeningTimes { get; set; } = new List<OpeningTime>();

    }
}
