using Microsoft.Data.SqlClient;
using ProjectLeaveManagementSystem.Helper.Interfaces;
using ProjectLeaveManagementSystem.Models;
using ProjectLeaveManagementSystem.Repository.Interfaces;

namespace ProjectLeaveManagementSystem.Repository.Implementations
{
    public class DepartmentRepository:IDepartmentRepository
    {
        private readonly IDbhelper _dbhelper;
        public DepartmentRepository(IDbhelper dbhelper)
        {
            _dbhelper = dbhelper;
            
        }
        public bool AddDepartment(DepartmentModel model)
        {
            try
            {
                using(SqlConnection con =_dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "insert into tbl_Department(DepartmentName)values(@DepartmentName)";
                    using(SqlCommand cmd =new SqlCommand(query,con))
                    {
                        cmd.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }

            }
            catch(Exception)
            {
                throw;
            }
            return false;
        }
        public List<DepartmentModel> DepartmentList()
        {
            List<DepartmentModel> departments = new List<DepartmentModel>();
            try
            {
                using(SqlConnection con = _dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "select * from tbl_Department order by CreatedDate desc";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using(SqlDataReader reader=cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                departments.Add(new DepartmentModel()
                                {
                                    DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                    DepartmentName = Convert.ToString(reader["DepartmentName"]),
                                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                                });
                            }
                        }
                    }
                }

            }
            catch(Exception)
            {
                throw;
            }
            return departments;
        }
        public bool DeleteDepartment(int departmentId)
        {
            try
            {
                using (SqlConnection con = _dbhelper.GetConnection())
                {
                    con.Open();

                    string query = "DELETE FROM tbl_Department WHERE DepartmentId=@DepartmentId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

                        int result = cmd.ExecuteNonQuery();

                        return result > 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
