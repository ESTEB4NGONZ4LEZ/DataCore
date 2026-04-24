using System;
using System.Collections.Generic;
using System.Linq;

namespace DataCore.Core.Metadata
{
    public sealed class EntityMetadata
    {
        public Type EntityType { get; }
        public string TableName { get; }
        public string Schema { get; }
        public IReadOnlyList<PropertyMetadata> Properties { get; }
        public IReadOnlyList<PropertyMetadata> PrimaryKeys { get; }

        public string FullTableName => string.IsNullOrEmpty(Schema)
            ? TableName
            : $"{Schema}.{TableName}";

        public EntityMetadata(Type entityType, string tableName, string schema, IReadOnlyList<PropertyMetadata> properties)
        {
            EntityType = entityType;
            TableName = tableName;
            Schema = schema;
            Properties = properties;
            PrimaryKeys = properties.Where(p => p.IsPrimaryKey).ToList();
        }
    }
}
