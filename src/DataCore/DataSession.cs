using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using DataCore.Core.Query;
using DataCore.Internal;

namespace DataCore
{
    public sealed class DataSession : IDataContext
    {
        private readonly DataSessionOptions _options;

        public DataSession(DataSessionOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        // ── Escritura ────────────────────────────────────────────────────────

        public int Insert<T>(T entity)
            => Execute(BuildInsert(entity));

        public async Task<int> InsertAsync<T>(T entity)
            => await ExecuteAsync(BuildInsert(entity)).ConfigureAwait(false);

        public int Update<T>(T entity)
            => Execute(BuildUpdate(entity));

        public async Task<int> UpdateAsync<T>(T entity)
            => await ExecuteAsync(BuildUpdate(entity)).ConfigureAwait(false);

        public int Delete<T>(params object[] keyValues)
            => Execute(BuildDelete<T>(keyValues));

        public async Task<int> DeleteAsync<T>(params object[] keyValues)
            => await ExecuteAsync(BuildDelete<T>(keyValues)).ConfigureAwait(false);

        // ── Lectura (Dapper) ─────────────────────────────────────────────────

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
        {
            using (var connection = _options.ConnectionFactory.CreateConnection())
            {
                await connection.OpenAsync().ConfigureAwait(false);
                return await connection.QueryAsync<T>(sql, param).ConfigureAwait(false);
            }
        }

        public async Task<T> QuerySingleOrDefaultAsync<T>(string sql, object param = null)
        {
            using (var connection = _options.ConnectionFactory.CreateConnection())
            {
                await connection.OpenAsync().ConfigureAwait(false);
                return await connection.QuerySingleOrDefaultAsync<T>(sql, param).ConfigureAwait(false);
            }
        }

        public async Task<IEnumerable<T>> ExecuteProcedureAsync<T>(string procedureName, object param = null)
        {
            using (var connection = _options.ConnectionFactory.CreateConnection())
            {
                await connection.OpenAsync().ConfigureAwait(false);
                return await connection.QueryAsync<T>(procedureName, param, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
            }
        }

        public async Task<T> ExecuteProcedureSingleAsync<T>(string procedureName, object param = null)
        {
            using (var connection = _options.ConnectionFactory.CreateConnection())
            {
                await connection.OpenAsync().ConfigureAwait(false);
                return await connection.QuerySingleOrDefaultAsync<T>(procedureName, param, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
            }
        }

        // ── Transacción ──────────────────────────────────────────────────────

        public DataTransaction BeginTransaction()
        {
            var connection = _options.ConnectionFactory.CreateConnection();
            connection.Open();
            var transaction = connection.BeginTransaction();
            return new DataTransaction(connection, transaction, _options.Provider);
        }

        public async Task<DataTransaction> BeginTransactionAsync()
        {
            var connection = _options.ConnectionFactory.CreateConnection();
            await connection.OpenAsync().ConfigureAwait(false);
            var transaction = await connection.BeginTransactionAsync().ConfigureAwait(false);
            return new DataTransaction(connection, transaction, _options.Provider);
        }

        // ── Privados ─────────────────────────────────────────────────────────

        private QueryResult BuildInsert<T>(T entity)
            => QueryBuilder.BuildInsert(entity, _options.Provider);

        private QueryResult BuildUpdate<T>(T entity)
            => QueryBuilder.BuildUpdate(entity, _options.Provider);

        private QueryResult BuildDelete<T>(object[] keyValues)
            => QueryBuilder.BuildDelete<T>(keyValues, _options.Provider);

        private int Execute(QueryResult queryResult)
        {
            using (var connection = _options.ConnectionFactory.CreateConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    CommandHelper.Apply(command, queryResult);
                    return command.ExecuteNonQuery();
                }
            }
        }

        private async Task<int> ExecuteAsync(QueryResult queryResult)
        {
            using (var connection = _options.ConnectionFactory.CreateConnection())
            {
                await connection.OpenAsync().ConfigureAwait(false);
                using (var command = connection.CreateCommand())
                {
                    CommandHelper.Apply(command, queryResult);
                    return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
        }
    }
}
