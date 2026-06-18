using BITE.Core.Entities;

namespace BITE.Infrastructure.Interfaces
{
    public interface IWebhookDeliveryDaoAsync
    {
        //Task CreateAsync(WebhookDelivery webhookDelivery);

        Task<IEnumerable<WebhookDelivery>> FindPendingAsync(int maxAttempts);

        Task MarkAsSentAsync(int webhookDeliveryId);

        Task MarkAsFailedAsync(int webhookDeliveryId, string errorMessage);
    }
}