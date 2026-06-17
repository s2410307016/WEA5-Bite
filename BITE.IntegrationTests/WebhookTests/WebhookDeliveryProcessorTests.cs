using BITE.Api.BackgroundServices;
using BITE.Core.Entities;
using BITE.Core.Interfaces;
using System.Net;
using Xunit;
using static BITE.IntegrationTests.FakeWebhookDeliveryDao;

namespace BITE.IntegrationTests;

public class WebhookDeliveryProcessorTests
{
    [Fact]
    public async Task ProcessPendingWebhooksAsync_WhenWebhookReturnsSuccess_ShouldMarkAsSent()
    {
        // Arrange
        var webhook = new WebhookDelivery
        {
            Id = 1,
            OrderId = 10,
            RestaurantId = 1,
            WebhookUrl = "https://example.com/webhook",
            Payload = """{"orderId":10}""",
            Attempts = 0,
            CreatedAt = DateTime.UtcNow
        };

        var dao = new FakeWebhookDeliveryDao([webhook]);

        var httpClientFactory = new FakeHttpClientFactory(
            new HttpResponseMessage(HttpStatusCode.OK));

        var processor = new WebhookDeliveryProcessor(
            dao,
            httpClientFactory);

        // Act
        await processor.ProcessPendingWebhooksAsync();

        // Assert
        Assert.Equal(1, dao.MarkAsSentCalls);
        Assert.Equal(0, dao.MarkAsFailedCalls);
        Assert.Equal(1, dao.LastSentWebhookDeliveryId);
    }

    [Fact]
    public async Task ProcessPendingWebhooksAsync_WhenWebhookFailsFiveTimes_ShouldNotTryAgainAfterFiveAttempts()
    {
        // Arrange
        var webhook = new WebhookDelivery
        {
            Id = 1,
            OrderId = 10,
            RestaurantId = 1,
            WebhookUrl = "https://example.com/webhook",
            Payload = """{"orderId":10}""",
            Attempts = 0,
            CreatedAt = DateTime.UtcNow
        };

        var dao = new FakeWebhookDeliveryDao([webhook]);

        var httpClientFactory = new FakeHttpClientFactory(
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                ReasonPhrase = "Internal Server Error"
            });

        var processor = new WebhookDeliveryProcessor(
            dao,
            httpClientFactory);

        // Act: 5 Durchläufe simulieren
        for (int i = 0; i < 5; i++)
        {
            await processor.ProcessPendingWebhooksAsync();
        }

        // 6. Durchlauf: darf nichts mehr machen,
        // weil Attempts jetzt 5 ist
        await processor.ProcessPendingWebhooksAsync();

        // Assert
        Assert.Equal(0, dao.MarkAsSentCalls);
        Assert.Equal(5, dao.MarkAsFailedCalls);
        Assert.Equal(5, webhook.Attempts);
    }
}

public class FakeWebhookDeliveryDao : IWebhookDeliveryDaoAsync
{
    private readonly List<WebhookDelivery> webhooks;

    public int MarkAsSentCalls { get; private set; }
    public int MarkAsFailedCalls { get; private set; }
    public int? LastSentWebhookDeliveryId { get; private set; }

    public FakeWebhookDeliveryDao(IEnumerable<WebhookDelivery> webhooks)
    {
        this.webhooks = webhooks.ToList();
    }

    public Task CreateAsync(WebhookDelivery webhookDelivery)
    {
        webhooks.Add(webhookDelivery);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<WebhookDelivery>> FindPendingAsync(int maxAttempts)
    {
        var result = webhooks
            .Where(w => w.SentAt is null)
            .Where(w => w.Attempts < maxAttempts)
            .OrderBy(w => w.CreatedAt)
            .AsEnumerable();

        return Task.FromResult(result);
    }

    public Task MarkAsSentAsync(int webhookDeliveryId)
    {
        MarkAsSentCalls++;
        LastSentWebhookDeliveryId = webhookDeliveryId;

        var webhook = webhooks.Single(w => w.Id == webhookDeliveryId);
        webhook.SentAt = DateTime.UtcNow;
        webhook.LastError = null;

        return Task.CompletedTask;
    }

    public Task MarkAsFailedAsync(int webhookDeliveryId, string errorMessage)
    {
        MarkAsFailedCalls++;

        var webhook = webhooks.Single(w => w.Id == webhookDeliveryId);
        webhook.Attempts++;
        webhook.LastError = errorMessage;

        return Task.CompletedTask;
    }
}

public class FakeHttpClientFactory : IHttpClientFactory
{
    private readonly HttpResponseMessage response;

    public FakeHttpClientFactory(HttpResponseMessage response)
    {
        this.response = response;
    }

    public HttpClient CreateClient(string name)
    {
        return new HttpClient(new FakeHttpMessageHandler(response));
    }
}

public class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage response;

    public FakeHttpMessageHandler(HttpResponseMessage response)
    {
        this.response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(response);
    }
}
