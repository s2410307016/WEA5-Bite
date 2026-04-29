//using System.Data;
//using Microsoft.Data.SqlClient;
//using BITE.Core.Interfaces;
//using System.Data.Common;

//namespace BITE.Infrastructure;

//public class DbConnectionFactory : IDbConnectionFactory
//{
//    private readonly string _connectionString;
//    private readonly string _providerName;

//    public DbConnectionFactory(string connectionString, string providerName)
//    {
//        _connectionString = connectionString;
//        _providerName = providerName;
//    }

//    public DbConnection CreateConnection()
//    {
//        var factory = DbProviderFactories.GetFactory(_providerName);
//        var connection = factory.CreateConnection();

//        if (connection == null)
//            throw new InvalidOperationException("Could not create connection");

//        connection.ConnectionString = _connectionString;
//        return connection;
//    }
//}