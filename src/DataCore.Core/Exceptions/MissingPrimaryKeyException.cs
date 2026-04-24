using System;

namespace DataCore.Core.Exceptions
{
    public sealed class MissingPrimaryKeyException : DataCoreException
    {
        public MissingPrimaryKeyException(Type entityType)
            : base($"Entity '{entityType.Name}' has no primary key defined. Use [PrimaryKey] or .HasKey() in the fluent builder.") { }
    }
}
