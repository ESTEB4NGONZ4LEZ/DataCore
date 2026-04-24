using System;

namespace DataCore.Core.Exceptions
{
    public class DataCoreException : Exception
    {
        public DataCoreException(string message) : base(message) { }
    }
}
