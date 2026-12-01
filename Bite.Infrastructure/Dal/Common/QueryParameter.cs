using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BITE.Infrastructure.Dal.Common
{
    public class QueryParameter(string name, object? value, DbType? dbType = null)
    {
        public string Name { get; } = name;
        public object? Value { get; } = value;
        public DbType? DbType { get; } = dbType;
    }
}
