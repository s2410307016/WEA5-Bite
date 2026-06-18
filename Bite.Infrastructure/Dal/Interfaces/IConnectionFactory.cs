using System.Data.Common;

namespace BITE.Infrastructure.Dal.Common
{
    public interface IConnectionFactory
    {
        public string ConnectionString { get; }
        public string ProviderName { get; }
        Task<DbConnection> CreateConnectionAsync();
    }
}
