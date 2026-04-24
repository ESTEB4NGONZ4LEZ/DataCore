using System;

namespace DataCore.Core.Exceptions
{
    public sealed class InvalidPrimaryKeyCountException : DataCoreException
    {
        public InvalidPrimaryKeyCountException(Type entityType, int expected, int received)
            : base($"Entity '{entityType.Name}' expects {expected} primary key value(s) but received {received}.") { }
    }
}
