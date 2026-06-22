using Microsoft.Data.SqlClient;
using ProjectLeaveManagementSystem.Helper.Interfaces;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;

namespace ProjectLeaveManagementSystem.Repository.Implementations
{
    public class LeaveTypeRepository:ILeaveTypeRepository
    {
        private readonly IDbhelper _dbhelper;
        public LeaveTypeRepository(IDbhelper dbhelper)
        {
            _dbhelper = dbhelper;
        }
        public bool AddLeaveType(LeaveTypeModel leaveType)
        {
            try
            {
                using(SqlConnection con=_dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "insert into tbl_LeaveType(LeaveTypeName)values(@LeaveTypeName)";
                    using(SqlCommand cmd= new SqlCommand(query,con))
                    {
                        cmd.Parameters.AddWithValue("@LeaveTypeName", leaveType.LeaveTypeName);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }

            }
            catch(Exception)
            {
                throw;
            }
        }

        public List<LeaveTypeModel> LeaveTypeList()
        {
            List<LeaveTypeModel> leaveTypes = new List<LeaveTypeModel>();
            try
            {
                using(SqlConnection con=_dbhelper.GetConnection())
                {
                    con.Open();
                    string query = "Select * from tbl_LeaveType order by CreatedDate desc";
                    using(SqlCommand cmd=new SqlCommand(query,con))
                    {
                        using(SqlDataReader reader=cmd.ExecuteReader())
                        {
                           while(reader.Read())
                            {
                                leaveTypes.Add(new LeaveTypeModel()
                                {
                                    LeaveTypeId = Convert.ToInt32(reader["LeaveTypeId"]),
                                    LeaveTypeName = Convert.ToString(reader["LeaveTypeName"]),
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
            return leaveTypes;
        }
    }
}
