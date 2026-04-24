using System.Collections.Generic;
using System.Linq;
using DataCore.Core.Exceptions;
using DataCore.Core.Metadata;
using DataCore.Core.Providers;
using DataCore.Core.Query;

namespace DataCore.QueryBuilders
{
    internal sealed class DeleteQueryBuilder
    {
        private readonly EntityMetadata _meta;
        private readonly IDatabaseProvider _provider;

        public DeleteQueryBuilder(EntityMetadata meta, IDatabaseProvider provider)
        {
            if (!meta.PrimaryKeys.Any())
                throw new MissingPrimaryKeyException(meta.EntityType);

            _meta     = meta;
            _provider = provider;
        }

        public QueryResult Build(object[] keyValues)
        {
            if (keyValues.Length != _meta.PrimaryKeys.Count)
                throw new InvalidPrimaryKeyCountException(_meta.EntityType, _meta.PrimaryKeys.Count, keyValues.Length);

            var parameters = _meta.PrimaryKeys
                .Select((pk, i) => new SqlParameter(_provider.FormatParameter($"p{i}"), keyValues[i]))
                .ToList();

            var whereClauses = _meta.PrimaryKeys
                .Select((pk, i) => $"{_provider.QuoteIdentifier(pk.ColumnName)} = {_provider.FormatParameter($"p{i}")}");

            var table = string.IsNullOrEmpty(_meta.Schema)
                ? _provider.QuoteIdentifier(_meta.TableName)
                : $"{_provider.QuoteIdentifier(_meta.Schema)}.{_provider.QuoteIdentifier(_meta.TableName)}";

            var sql = $"DELETE FROM {table} WHERE {string.Join(" AND ", whereClauses)}";

            return new QueryResult(sql, parameters);
        }
    }
}
