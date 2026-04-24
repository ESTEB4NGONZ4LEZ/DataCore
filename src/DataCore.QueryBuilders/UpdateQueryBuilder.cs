using System.Collections.Generic;
using System.Linq;
using DataCore.Core.Exceptions;
using DataCore.Core.Metadata;
using DataCore.Core.Providers;
using DataCore.Core.Query;

namespace DataCore.QueryBuilders
{
    internal sealed class UpdateQueryBuilder
    {
        private readonly EntityMetadata _meta;
        private readonly IDatabaseProvider _provider;

        public UpdateQueryBuilder(EntityMetadata meta, IDatabaseProvider provider)
        {
            if (!meta.PrimaryKeys.Any())
                throw new MissingPrimaryKeyException(meta.EntityType);

            _meta     = meta;
            _provider = provider;
        }

        public QueryResult Build(object entity)
        {
            var setProps   = _meta.Properties.Where(p => !p.IsIgnored && !p.IsPrimaryKey).ToList();
            var whereProps = _meta.PrimaryKeys.ToList();

            var parameters = new List<SqlParameter>();
            var idx = 0;

            var setClauses = setProps.Select(p =>
            {
                var paramName = _provider.FormatParameter($"p{idx++}");
                parameters.Add(new SqlParameter(paramName, p.PropertyInfo.GetValue(entity)));
                return $"{_provider.QuoteIdentifier(p.ColumnName)} = {paramName}";
            });

            var whereClauses = whereProps.Select(p =>
            {
                var paramName = _provider.FormatParameter($"p{idx++}");
                parameters.Add(new SqlParameter(paramName, p.PropertyInfo.GetValue(entity)));
                return $"{_provider.QuoteIdentifier(p.ColumnName)} = {paramName}";
            });

            var table = string.IsNullOrEmpty(_meta.Schema)
                ? _provider.QuoteIdentifier(_meta.TableName)
                : $"{_provider.QuoteIdentifier(_meta.Schema)}.{_provider.QuoteIdentifier(_meta.TableName)}";

            var sql = $"UPDATE {table} SET {string.Join(", ", setClauses)} WHERE {string.Join(" AND ", whereClauses)}";

            return new QueryResult(sql, parameters);
        }
    }
}
