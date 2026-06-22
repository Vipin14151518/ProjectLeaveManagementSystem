using Microsoft.Data.SqlClient;
using ProjectLeaveManagementSystem.Helper.Interfaces;

namespace ProjectLeaveManagementSystem.Helper.Implementations
{
    public class Dbhelper:IDbhelper
    {
        private readonly string? _connectionString;
        public Dbhelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection");
            
        }
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
