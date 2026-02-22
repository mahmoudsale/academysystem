using Academy.Shared.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace Academy.Shared.ConnectionFactory
{
    public class GenericConnectionFactory : IGenericConnectionFactory
    {
        private readonly string _DBConnection;

        public GenericConnectionFactory(IOptions<ConnectionStrings> dataConfiguration)
        {
            _DBConnection = dataConfiguration.Value.DBConnection;
        }


        public IDbConnection GetConnection()
        {
            return new SqlConnection(_DBConnection);
        }
    }
}
