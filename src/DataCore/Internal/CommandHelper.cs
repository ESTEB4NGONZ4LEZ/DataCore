using System;
using System.Data.Common;
using DataCore.Core.Query;

namespace DataCore.Internal
{
    internal static class CommandHelper
    {
        internal static void Apply(DbCommand command, QueryResult queryResult)
        {
            command.CommandText = queryResult.Sql;

            foreach (var sqlParam in queryResult.Parameters)
            {
                var dbParam = command.CreateParameter();
                dbParam.ParameterName = sqlParam.Name;
                dbParam.Value = sqlParam.Value ?? DBNull.Value;
                command.Parameters.Add(dbParam);
            }
        }
    }
}
