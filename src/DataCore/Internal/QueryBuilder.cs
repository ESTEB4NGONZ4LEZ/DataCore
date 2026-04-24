using DataCore.Core.Metadata;
using DataCore.Core.Providers;
using DataCore.Core.Query;
using DataCore.QueryBuilders;

namespace DataCore.Internal
{
    internal static class QueryBuilder
    {
        internal static QueryResult BuildInsert<T>(T entity, IDatabaseProvider provider)
        {
            var meta = MetadataCache.GetOrBuild<T>();
            return new InsertQueryBuilder(meta, provider).Build(entity);
        }

        internal static QueryResult BuildUpdate<T>(T entity, IDatabaseProvider provider)
        {
            var meta = MetadataCache.GetOrBuild<T>();
            return new UpdateQueryBuilder(meta, provider).Build(entity);
        }

        internal static QueryResult BuildDelete<T>(object[] keyValues, IDatabaseProvider provider)
        {
            var meta = MetadataCache.GetOrBuild<T>();
            return new DeleteQueryBuilder(meta, provider).Build(keyValues);
        }
    }
}
