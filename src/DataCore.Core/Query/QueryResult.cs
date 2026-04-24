using System.Collections.Generic;

namespace DataCore.Core.Query
{
    public readonly struct QueryResult
    {
        public string Sql { get; }
        public IReadOnlyList<SqlParameter> Parameters { get; }

        public QueryResult(string sql, IReadOnlyList<SqlParameter> parameters)
        {
            Sql = sql;
            Parameters = parameters;
        }
    }
}
