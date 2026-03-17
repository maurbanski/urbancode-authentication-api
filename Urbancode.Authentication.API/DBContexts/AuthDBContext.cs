using Npgsql;
using System.Data;
using System.Data.SqlClient;

namespace Urbancode.Authentication.API.DBContexts
{
    public class AuthDBContext : IAuthDBContext
    {
        private readonly string _connectionString;

        public AuthDBContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AuthDB");
        }

        public IDbConnection Connection => new NpgsqlConnection(_connectionString);
    }
}
