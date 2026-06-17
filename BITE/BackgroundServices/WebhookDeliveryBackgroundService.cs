namespace BITE.Api.BackgroundServices;

public class WebhookDeliveryBackgroundService(
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    private static readonly TimeSpan Delay = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceScopeFactory.CreateScope();

            var processor = scope.ServiceProvider
                .GetRequiredService<WebhookDeliveryProcessor>();

            await processor.ProcessPendingWebhooksAsync(stoppingToken);

            await Task.Delay(Delay, stoppingToken);
        }
    }
}