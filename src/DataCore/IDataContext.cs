using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataCore
{
    public interface IDataContext
    {
        int Insert<T>(T entity);
        Task<int> InsertAsync<T>(T entity);

        int Update<T>(T entity);
        Task<int> UpdateAsync<T>(T entity);

        int Delete<T>(params object[] keyValues);
        Task<int> DeleteAsync<T>(params object[] keyValues);

        Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null);
        Task<T> QuerySingleOrDefaultAsync<T>(string sql, object param = null);

        Task<IEnumerable<T>> ExecuteProcedureAsync<T>(string procedureName, object param = null);
        Task<T> ExecuteProcedureSingleAsync<T>(string procedureName, object param = null);
    }
}
