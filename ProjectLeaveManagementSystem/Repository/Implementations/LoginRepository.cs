using Microsoft.Data.SqlClient;
using ProjectLeaveManagementSystem.Helper.Interfaces;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;

namespace ProjectLeaveManagementSystem.Repository.Implementations
{
    public class LoginRepository:ILoginRepository
    {
        private readonly IDbhelper _dbhelper;
        public LoginRepository(IDbhelper dbhelper)
        {
            _dbhelper = dbhelper; 
        }

        public EmployeeModel Login(LoginModel model)
        {
            EmployeeModel employees = null;
            try
            {
                using(SqlConnection con =_dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "SELECT e.*, r.RoleName, d.DepartmentName FROM tbl_Employees as e INNER JOIN tbl_Roles as r ON e.RoleId = r.RoleId INNER JOIN tbl_Department as d ON e.DepartmentId = d.DepartmentId WHERE Email = @Email AND Password = @Password";
                    using(SqlCommand cmd=new SqlCommand(query,con))
                    {
                        cmd.Parameters.AddWithValue("@Email", model.Email);
                        cmd.Parameters.AddWithValue("@Password", model.Password);


                        using(SqlDataReader reader=cmd.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                employees = new EmployeeModel
                                {
                                    EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                                    Name = Convert.ToString(reader["Name"]),
                                    RoleName = Convert.ToString(reader["RoleName"])
                                };
                            }
                        }
                    }

                }

            }
            catch(Exception)
            {
                throw;
            }
            return employees;

        }
    }
}
