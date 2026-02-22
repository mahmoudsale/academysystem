using System.Data;

namespace Academy.Shared.ConnectionFactory
{
    public interface IGenericConnectionFactory
    {
        IDbConnection GetConnection();
    }
}
