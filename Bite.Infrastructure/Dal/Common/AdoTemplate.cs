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

        private static void AddParameters(DbCommand command, QueryParameter[] parameters)
        {
            foreach (QueryParameter p in parameters)
            {
                DbParameter parameter = command.CreateParameter();
                parameter.ParameterName = p.Name;
                parameter.Value = p.Value ?? DBNull.Value;
                if (p.DbType is { } dbType)
                {
                    parameter.DbType = dbType;
                }
                command.Parameters.Add(parameter);
            }
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, RowMapper<T> mapper, params QueryParameter[] parameters)
        {
            await using DbConnection connection = await factory.CreateConnectionAsync();
            return await QueryAsync(connection, sql, mapper, parameters);
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(DbConnection connection,
                                                        string sql,
                                                        RowMapper<T> mapper,
                                                        params QueryParameter[] parameters)
        {
            await using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;

            AddParameters(command, parameters);

            await using DbDataReader reader = await command.ExecuteReaderAsync();

            IList<T> items = [];

            while (await reader.ReadAsync())
            {
                items.Add(mapper(reader));
            }

            return items;
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(DbConnection connection,
                                                        DbTransaction transaction,
                                                        string sql,
                                                        RowMapper<T> mapper,
                                                        params QueryParameter[] parameters)
        {

            await using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.Transaction = transaction;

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

            AddParameters(command, parameters);

            return await command.ExecuteNonQueryAsync();
        }

        public async Task<T?> QuerySingleAsync<T>(string sql, RowMapper<T> rowMapper, params QueryParameter[] parameters)
        {
            var result = await QueryAsync<T>(sql, rowMapper, parameters);
            return result.SingleOrDefault();
        }

        public async Task<T?> QuerySingleAsync<T>(DbConnection connection, DbTransaction transaction, string sql, RowMapper<T> rowMapper, params QueryParameter[] parameters)
        {
            var result = await QueryAsync<T>(connection, transaction, sql, rowMapper, parameters);
            return result.SingleOrDefault();
        }

        public async Task<T?> ExecuteScalarAsync<T>(DbConnection connection, DbTransaction transaction, string sql, params QueryParameter[] parameters) // gives back exactly 1 value/object
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;

            AddParameters(command, parameters);

            object? result = await command.ExecuteScalarAsync();

            if (result is null || result == DBNull.Value)
            {
                return default;
            }

            return (T)result;
        }

        public async Task<T?> ExecuteScalarAsync<T>(string sql, params QueryParameter[] parameters) // overloaded, connection/transaction not alwaye needed
        {
            using DbConnection connection = await factory.CreateConnectionAsync();

            using DbCommand command = connection.CreateCommand();
            command.CommandText = sql;

            AddParameters(command, parameters);

            object? result = await command.ExecuteScalarAsync();

            if (result is null || result == DBNull.Value)
            {
                return default;
            }

            return (T)result;
        }
    }
}
