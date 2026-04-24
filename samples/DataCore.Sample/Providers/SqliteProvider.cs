using System.Data.Common;
using DataCore.Core.Providers;
using Microsoft.Data.Sqlite;

namespace DataCore.Sample.Providers
{
    public sealed class SqliteProvider : IDatabaseProvider
    {
        public string QuoteIdentifier(string identifier) => $"\"{identifier}\"";
        public string FormatParameter(string name) => $"@{name}";
    }

    public sealed class SqliteConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqliteConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbConnection CreateConnection() => new SqliteConnection(_connectionString);
    }
}
