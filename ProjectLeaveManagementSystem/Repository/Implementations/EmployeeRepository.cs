using Microsoft.Data.SqlClient;
using ProjectLeaveManagementSystem.Helper.Interfaces;
using ProjectLeaveManagementSystem.Models;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;
using ProjectLeaveManagementSystem.Services.Implementations;

namespace ProjectLeaveManagementSystem.Repository.Implementations
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly IDbhelper _dbhelper;
        public EmployeeRepository(IDbhelper dbhelper)
        {
            _dbhelper = dbhelper;

        }
        public bool AddEmployee(EmployeeModel model)
        {
            try
            {
                using (SqlConnection con = _dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "insert into tbl_Employees(Name,Email,Password,Phone,Address,Salary,RoleId,DepartmentId)values(@Name,@Email,@Password,@Phone,@Address,@Salary,@RoleId,@DepartmentId)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", model.Name);
                        cmd.Parameters.AddWithValue("@Email", model.Email);
                        cmd.Parameters.AddWithValue("@Password", model.Password);
                        cmd.Parameters.AddWithValue("@Phone", model.Phone);
                        cmd.Parameters.AddWithValue("@Address", model.Address);
                        cmd.Parameters.AddWithValue("@Salary", model.Salary);
                        cmd.Parameters.AddWithValue("@RoleId", 2);
                        cmd.Parameters.AddWithValue("@DepartmentId", model.DepartmentId);




                        int res = cmd.ExecuteNonQuery();
                        return res > 0;
                    }
                }

            }
            catch (Exception)
            {
                throw;
            }
            return false;


          
        }

        public List<EmployeeModel> EmployeeList()
        {

            List<EmployeeModel> employees = new List<EmployeeModel>();
            try
            {
                using (SqlConnection con = _dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "SELECT E.*, D.DepartmentName FROM tbl_Employees as E INNER JOIN tbl_Department AS D ON E. DepartmentId = D.DepartmentId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employees.Add(new EmployeeModel()
                                {
                                    Name = Convert.ToString(reader["Name"]),
                                    Email = Convert.ToString(reader["Email"]),
                                    Password = Convert.ToString(reader["Password"]),
                                    Phone = Convert.ToString(reader["Phone"]),
                                    Address = Convert.ToString(reader["Address"]),
                                    Salary = Convert.ToDecimal(reader["Salary"]),
                                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                    DepartmentName = Convert.ToString(reader["DepartmentName"]),
                                   
                                    
                                });
                            }
                        }
                    }
                }

            }
            catch (Exception)
            {
                throw;
            }
            return employees;
        }

       
    }
}
