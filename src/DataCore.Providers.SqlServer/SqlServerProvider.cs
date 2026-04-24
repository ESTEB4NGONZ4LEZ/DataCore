using DataCore.Core.Providers;

namespace DataCore.Providers.SqlServer
{
    public sealed class SqlServerProvider : IDatabaseProvider
    {
        public string QuoteIdentifier(string identifier) => $"[{identifier}]";
        public string FormatParameter(string name) => $"@{name}";
    }
}
