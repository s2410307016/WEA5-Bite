using BITE.Infrastructure.Dal.Ado;
using BITE.Infrastructure.Dal.Common;
using Microsoft.Extensions.Configuration;

namespace BITE.Tests.Infrastructure;

public class AdoRestaurantDaoTests // DI is not working with Tests in XUnit, so we create Factory
{
    private IConnectionFactory CreateFactory()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        return DefaultConnectionFactory.FromConfiguration(
            config,
            "BiteDb",
            "ProviderName"
        );
    }

    [Fact]
    public async Task FindAllAsync_ReturnsRestaurants()
    {
        var factory = CreateFactory();
        var dao = new AdoRestaurantDao(factory);

        var result = (await dao.FindAllAsync()).ToList();

        Assert.NotEmpty(result);
    }
}