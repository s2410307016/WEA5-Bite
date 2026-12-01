using BITE.Api.BackgroundServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BITE.IntegrationTests;

public class BiteWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // HTTP/DB tests must not deliver real webhooks to external restaurants.
            var worker = services.SingleOrDefault(d => d.ServiceType == typeof(IHostedService)
                && d.ImplementationType == typeof(WebhookDeliveryBackgroundService));
            if (worker is not null)
            {
                services.Remove(worker);
            }
        });
    }
}
