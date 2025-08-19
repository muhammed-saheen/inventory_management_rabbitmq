using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;

namespace Shared.Database
{
    public interface IConnectionFactory
    {
        public IDbConnection CreateConnection();
    }
    public class ConnectionFactory: IConnectionFactory
    {
        private readonly IConfiguration _config;

        public ConnectionFactory(IConfiguration config)
        {
            _config = config;
        }

        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(_config.GetConnectionString("DefaultConnection"));
        }
    }
}
