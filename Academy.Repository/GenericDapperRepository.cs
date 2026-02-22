using Academy.Shared.ConnectionFactory;
using Dapper;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace Academy.Repository
{
    public class GenericDapperRepository : IGenericDapperRepository
    {
        private readonly IGenericConnectionFactory _connectionFactory;
        private readonly ITimeZoneConverter _tz;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GenericDapperRepository(IGenericConnectionFactory connectionFactory, IHttpContextAccessor httpContextAccessor, ITimeZoneConverter tz)
        {
            _connectionFactory = connectionFactory;
            _httpContextAccessor = httpContextAccessor;
            _tz = tz;
        }
        private async Task<T> Execute<T>(Func<IDbConnection, string, object, Task<T>> func, string sql, object args = null)
        {
            using (var connection = _connectionFactory.GetConnection())
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                T result;
                result = await func(connection, sql, args);
                return result;
            }
        }

        public async Task<T> GetAsync<T>(string sql, object args = null)
        {
            return await Execute((c, s, p) => c.QueryFirstOrDefaultAsync<T>(s, p), sql, args);
        }
        public async Task<IEnumerable<T>> GetManyAsync<T>(string sql, object args = null, CommandType commandType = CommandType.StoredProcedure)
        {
            return await Execute((c, s, p) => c.QueryAsync<T>(s, p, null, null, commandType), sql, args);
            //var result = await Execute((c, s, p) => c.QueryAsync<T>(s, p, null, null, commandType), sql, args);
            //return ConvertDateTimes(result);
        }
        public async Task<T> ExecuteScalarAsync<T>(string sql, object args = null, CommandType commandType = CommandType.StoredProcedure)
        {
            return await Execute((c, s, p) => c.ExecuteScalarAsync<T>(s, p, null, null, commandType), sql, args);
        }
        public async Task ExecuteActionAsync(string sql, object args = null, CommandType commandType = CommandType.StoredProcedure)
        {
            await Execute((c, s, p) => c.ExecuteAsync(s, p, null, null, commandType), sql, args);
        }


        private IEnumerable<T> ConvertDateTimes<T>(IEnumerable<T> records)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            //if (user == null || !user.Identity.IsAuthenticated || !user.IsInRole("Admin"))
            //    return records; // No conversion for non-admins

            foreach (var record in records)
            {
                var props = typeof(T).GetProperties()
                    .Where(p => p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?));

                foreach (var prop in props)
                {
                    var value = prop.GetValue(record);
                    if (value != null)
                    {
                        var newValue = _tz.ConvertToCityTime((DateTime)value);
                        prop.SetValue(record, newValue);
                    }
                }
            }

            return records;
        }

    }



}
