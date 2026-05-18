using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;

namespace BITE.Infrastructure.Dal.Common
{
    public class AdoTemplate(IConnectionFactory factory)
    {
        public delegate T RowMapper<out T>(IDataRecord row);

        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            RowMapper<T> mapper,
            params QueryParameter[] parameters)
        {
            using DbConnection connection = await factory.CreateConnectionAsync();

            using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;

            AddParameters(command, parameters);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            IList<T> items = [];

            while (await reader.ReadAsync())
            {
                items.Add(mapper(reader));
            }

            return items;
        }

        public async Task<int> ExecuteAsync(string sql, params QueryParameter[] parameters)
        {
            using DbConnection connection = await factory.CreateConnectionAsync();

            using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;

            AddParameters(command, parameters);

            return await command.ExecuteNonQueryAsync();
        }

        public async Task<int> ExecuteAsync(DbConnection connection, DbTransaction transaction, string sql, params QueryParameter[] parameters)
        {
            await using var command = connection.CreateCommand();

            command.CommandText = sql;
            command.Transaction = transaction;

            foreach (var parameter in parameters)
            {
                var dbParameter = command.CreateParameter();
                dbParameter.ParameterName = parameter.Name;
                dbParameter.Value = parameter.Value;

                command.Parameters.Add(dbParameter);
            }

            return await command.ExecuteNonQueryAsync();
        }

        private static void AddParameters(DbCommand command, QueryParameter[] parameters)
        {
            foreach (QueryParameter p in parameters)
            {
                DbParameter parameter = command.CreateParameter();
                parameter.ParameterName = p.Name;
                parameter.Value = p.Value ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
        }

        public async Task<T?> QuerySingleAsync<T>(string sql, RowMapper<T> rowMapper, params QueryParameter[] parameters)
        {
            var result = await QueryAsync<T>(sql, rowMapper, parameters);
            return result.SingleOrDefault();
        }

        public async Task<object?> ExecuteScalarAsync( // gives back exactly 1 value/object
            DbConnection connection,
            DbTransaction transaction,
            string sql,
            params QueryParameter[] parameters)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;

            AddParameters(command, parameters);

            return await command.ExecuteScalarAsync();
        }

        public async Task<object?> ExecuteScalarAsync( // overloaded, connection/transaction not alwaye needed
            string sql,
            params QueryParameter[] parameters)
        {
            using DbConnection connection = await factory.CreateConnectionAsync();

            using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;

            AddParameters(command, parameters);

            return await command.ExecuteScalarAsync();
        }
    }
}
