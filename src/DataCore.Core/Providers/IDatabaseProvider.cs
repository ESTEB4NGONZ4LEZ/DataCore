namespace DataCore.Core.Providers
{
    public interface IDatabaseProvider
    {
        string QuoteIdentifier(string identifier);
        string FormatParameter(string name);
    }
}
