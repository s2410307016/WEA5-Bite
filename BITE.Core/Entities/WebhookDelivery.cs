namespace BITE.Core.Entities
{
    public class WebhookDelivery
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int RestaurantId { get; set; }
        public required string WebhookUrl { get; set; }
        public required string Payload { get; set; }
        public int Attempts { get; set; }
        public string? LastError { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}