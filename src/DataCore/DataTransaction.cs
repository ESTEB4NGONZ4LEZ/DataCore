using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DataCore.Core.Providers;
using DataCore.Core.Query;
using DataCore.Internal;

namespace DataCore
{
    public sealed class DataTransaction : IDataContext, IDisposable, IAsyncDisposable
    {
        private readonly DbConnection _connection;
        private readonly DbTransaction _transaction;
        private readonly IDatabaseProvider _provider;
        private bool _completed;
        private bool _disposed;

        internal DataTransaction(DbConnection connection, DbTransaction transaction, IDatabaseProvider provider)
        {
            _connection  = connection;
            _transaction = transaction;
            _provider    = provider;
        }

        // ── Escritura ────────────────────────────────────────────────────────

        public int Insert<T>(T entity)
        {
            var queryResult = BuildInsert(entity);
            using (var command = CreateCommand())
            {
                CommandHelper.Apply(command, queryResult);
                return command.ExecuteNonQuery();
            }
        }

        public async Task<int> InsertAsync<T>(T entity)
        {
            var queryResult = BuildInsert(entity);
            using (var command = CreateCommand())
            {
                CommandHelper.Apply(command, queryResult);
                return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        public int Update<T>(T entity)
        {
            var queryResult = BuildUpdate(entity);
            using (var command = CreateCommand())
            {
                CommandHelper.Apply(command, queryResult);
                return command.ExecuteNonQuery();
            }
        }

        public async Task<int> UpdateAsync<T>(T entity)
        {
            var queryResult = BuildUpdate(entity);
            using (var command = CreateCommand())
            {
                CommandHelper.Apply(command, queryResult);
                return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        public int Delete<T>(params object[] keyValues)
        {
            var queryResult = BuildDelete<T>(keyValues);
            using (var command = CreateCommand())
            {
                CommandHelper.Apply(command, queryResult);
                return command.ExecuteNonQuery();
            }
        }

        public async Task<int> DeleteAsync<T>(params object[] keyValues)
        {
            var queryResult = BuildDelete<T>(keyValues);
            using (var command = CreateCommand())
            {
                CommandHelper.Apply(command, queryResult);
                return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        // ── Lectura (Dapper — comparte conexión y transacción activas) ────────

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
            => await _connection.QueryAsync<T>(sql, param, _transaction).ConfigureAwait(false);

        public async Task<T> QuerySingleOrDefaultAsync<T>(string sql, object param = null)
            => await _connection.QuerySingleOrDefaultAsync<T>(sql, param, _transaction).ConfigureAwait(false);

        public async Task<IEnumerable<T>> ExecuteProcedureAsync<T>(string procedureName, object param = null)
            => await _connection.QueryAsync<T>(procedureName, param, _transaction, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

        public async Task<T> ExecuteProcedureSingleAsync<T>(string procedureName, object param = null)
            => await _connection.QuerySingleOrDefaultAsync<T>(procedureName, param, _transaction, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

        // ── Control de transacción ───────────────────────────────────────────

        public void Commit()
        {
            EnsureNotCompleted();
            _transaction.Commit();
            _completed = true;
        }

        public async Task CommitAsync()
        {
            EnsureNotCompleted();
            await _transaction.CommitAsync().ConfigureAwait(false);
            _completed = true;
        }

        public void Rollback()
        {
            EnsureNotCompleted();
            _transaction.Rollback();
            _completed = true;
        }

        public async Task RollbackAsync()
        {
            EnsureNotCompleted();
            await _transaction.RollbackAsync().ConfigureAwait(false);
            _completed = true;
        }

        public void Dispose()
        {
            if (_disposed) return;

            if (!_completed)
                _transaction.Rollback();

            _transaction.Dispose();
            _connection.Dispose();
            _disposed = true;
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;

            if (!_completed)
                await _transaction.RollbackAsync().ConfigureAwait(false);

            await _transaction.DisposeAsync().ConfigureAwait(false);
            await _connection.DisposeAsync().ConfigureAwait(false);
            _disposed = true;
        }

        // ── Privados ─────────────────────────────────────────────────────────

        private QueryResult BuildInsert<T>(T entity)
            => QueryBuilder.BuildInsert(entity, _provider);

        private QueryResult BuildUpdate<T>(T entity)
            => QueryBuilder.BuildUpdate(entity, _provider);

        private QueryResult BuildDelete<T>(object[] keyValues)
            => QueryBuilder.BuildDelete<T>(keyValues, _provider);

        private DbCommand CreateCommand()
        {
            var command = _connection.CreateCommand();
            command.Transaction = _transaction;
            return command;
        }

        private void EnsureNotCompleted()
        {
            if (_completed)
                throw new InvalidOperationException("The transaction has already been committed or rolled back.");
            if (_disposed)
                throw new ObjectDisposedException(nameof(DataTransaction));
        }
    }
}
