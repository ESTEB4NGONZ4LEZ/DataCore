using System.Data.Common;
using DataCore.Core.Providers;
using Microsoft.Data.SqlClient;

namespace DataCore.Providers.SqlServer
{
    public sealed class SqlServerConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlServerConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
