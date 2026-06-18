namespace BITE.Api.BackgroundServices;

public class WebhookDeliveryBackgroundService(
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    private static readonly TimeSpan Delay = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceScopeFactory.CreateScope();

                var processor = scope.ServiceProvider
                    .GetRequiredService<WebhookDeliveryProcessor>();

                await processor.ProcessPendingWebhooksAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // normales Beenden der Anwendung
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Webhook background service error: {ex.Message}");
            }

            try
            {
                await Task.Delay(Delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // normales Beenden der Anwendung
            }
        }
    }
}