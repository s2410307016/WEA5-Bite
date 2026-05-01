using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace BITE.Infrastructure.Dal.Common
{
    public interface IConnectionFactory
    {
        public string ConnectionString { get; }
        public string ProviderName { get; }
        Task<DbConnection> CreateConnectionAsync();
    }
}
