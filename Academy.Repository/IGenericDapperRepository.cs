using System.Data;

namespace Academy.Repository
{
    public interface IGenericDapperRepository
    {
        Task<IEnumerable<T>> GetManyAsync<T>(string sql, object args = null, CommandType commandType = CommandType.StoredProcedure);
        Task<T> GetAsync<T>(string sql, object args = null);
        Task<T> ExecuteScalarAsync<T>(string sql, object args = null, CommandType commandType = CommandType.StoredProcedure);
        Task ExecuteActionAsync(string sql, object args = null, CommandType commandType = CommandType.StoredProcedure);
    }
}
