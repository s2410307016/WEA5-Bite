using BITE.Infrastructure.Interfaces;
using System.Text;

namespace BITE.Api.BackgroundServices;

public class WebhookDeliveryProcessor(
    IWebhookDeliveryDaoAsync webhookDeliveryDao,
    IHttpClientFactory httpClientFactory)
{
    private const int MaxAttempts = 5;

    public async Task ProcessPendingWebhooksAsync(CancellationToken cancellationToken = default)
    {
        var pendingWebhooks = await webhookDeliveryDao.FindPendingAsync(MaxAttempts);

        var httpClient = httpClientFactory.CreateClient();

        foreach (var webhook in pendingWebhooks)
        {
            try
            {
                using var content = new StringContent(
                    webhook.Payload,
                    Encoding.UTF8,
                    "application/json");

                var response = await httpClient.PostAsync(
                    webhook.WebhookUrl,
                    content,
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    await webhookDeliveryDao.MarkAsSentAsync(webhook.Id);
                }
                else
                {
                    await webhookDeliveryDao.MarkAsFailedAsync(
                        webhook.Id,
                        $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                await webhookDeliveryDao.MarkAsFailedAsync(webhook.Id, ex.Message);
            }
        }
    }
}