using BITE.Core.Interfaces;
using System.Text;

namespace BITE.Api.BackgroundServices
{
    public class WebhookDeliveryBackgroundService(
        IServiceScopeFactory serviceScopeFactory,
        IHttpClientFactory httpClientFactory) : BackgroundService
    {

        private const int MaxAttempts = 5;
        private static readonly TimeSpan Delay = TimeSpan.FromSeconds(30);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessPendingWebhooksAsync(stoppingToken);

                await Task.Delay(Delay, stoppingToken);
            }
        }

        private async Task ProcessPendingWebhooksAsync(CancellationToken cancellationToken)
        {
            // Background service is basicly a singleton thats why we shouldn't get a Scoped Service directly
            using var scope = serviceScopeFactory.CreateScope();

            var webhookDeliveryDao = scope.ServiceProvider.GetRequiredService<IWebhookDeliveryDaoAsync>();

            var pendingWebhooks = await webhookDeliveryDao.FindPendingAsync(MaxAttempts);

            var httpClient = httpClientFactory.CreateClient();

            foreach (var webhook in pendingWebhooks)
            {
                try
                {
                    using var content = new StringContent(webhook.Payload, Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(webhook.WebhookUrl, content, cancellationToken);

                    if (response.IsSuccessStatusCode)
                    {
                        await webhookDeliveryDao.MarkAsSentAsync(webhook.Id);
                    }
                    else
                    {
                        await webhookDeliveryDao.MarkAsFailedAsync(webhook.Id, $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    await webhookDeliveryDao.MarkAsFailedAsync(webhook.Id, ex.Message);
                }
            }
        }
    }
}