using System.Data.Common;

namespace DataCore.Core.Providers
{
    public interface IDbConnectionFactory
    {
        DbConnection CreateConnection();
    }
}
