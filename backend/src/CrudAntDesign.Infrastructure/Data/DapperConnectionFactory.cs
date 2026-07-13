using System.Data;
using MySqlConnector;

namespace CrudAntDesign.Infrastructure.Data;

public class DapperConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DapperConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
}
