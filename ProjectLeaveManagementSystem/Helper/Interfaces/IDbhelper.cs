using Microsoft.Data.SqlClient;

namespace ProjectLeaveManagementSystem.Helper.Interfaces
{
    public interface IDbhelper
    {
        public SqlConnection GetConnection();
    }
}
