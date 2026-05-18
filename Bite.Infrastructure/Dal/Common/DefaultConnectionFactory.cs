using BITE.Infrastructure.Dal.Common;
using BITE.Infrastructure.Utils;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

public class DefaultConnectionFactory : IConnectionFactory
{
    private readonly DbProviderFactory dbProviderFactory;

    public static IConnectionFactory FromConfiguration(IConfiguration configuration, string connectionConfigName, string providerConfigName)
    {
        (string connectionString, string providerName) =
          ConfigurationUtil.GetConnectionParameters(configuration, connectionConfigName, providerConfigName);
        return new DefaultConnectionFactory(connectionString, providerName);
    }

    public DefaultConnectionFactory(string connectionString, string providerName)
    {
        //var envPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env");
        //var password = EnvUtil.Get("SA_PASSWORD", envPath);

        var password = Environment.GetEnvironmentVariable("SA_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Environment variable 'SA_PASSWORD' is not set.");
        }

        this.ConnectionString = connectionString.Replace("{PASSWORD}", password);
        this.ProviderName = providerName;

        DbUtil.RegisterAdoProviders();
        this.dbProviderFactory = DbProviderFactories.GetFactory(providerName);
    }

    public string ConnectionString { get; }

    public string ProviderName { get; }

    public async Task<DbConnection> CreateConnectionAsync()
    {
        var connection = dbProviderFactory.CreateConnection();
        if (connection == null)
        {
            throw new InvalidOperationException(
              $"{nameof(DbProviderFactories.GetFactory)} connection could not be created.");
        }

        connection.ConnectionString = this.ConnectionString;
        await connection.OpenAsync();
        return connection;
    }
}