using DataCore.Core.Providers;

namespace DataCore
{
    public sealed class DataSessionOptions
    {
        public IDatabaseProvider Provider { get; set; }
        public IDbConnectionFactory ConnectionFactory { get; set; }
    }
}
