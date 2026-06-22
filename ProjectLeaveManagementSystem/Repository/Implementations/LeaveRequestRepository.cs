using Microsoft.Data.SqlClient;
using ProjectLeaveManagementSystem.Helper.Interfaces;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;

namespace ProjectLeaveManagementSystem.Repository.Implementations
{
    public class LeaveRequestRepository:ILeaveRequestRepository
    {
        private readonly IDbhelper _dbhelper;
        public LeaveRequestRepository(IDbhelper dbhelper)
        {
            _dbhelper = dbhelper;
        }
        public bool AddLeaveRequest(LeavesRequestModel leavesRequests)
        {
            try
            {
                using(SqlConnection con=_dbhelper.GetConnection())
                {
                    con.Open();
                    string query = @"insert into tbl_LeaveRequests
                     (EmployeeId,LeaveTypeId,FromDate,ToDate,Reason,Status,CreatedDate)
                          values
                         (@EmployeeId,@LeaveTypeId,@FromDate,@ToDate,@Reason,@Status,@CreatedDate)";
                    using (SqlCommand cmd=new SqlCommand(query,con))
                    {
                        cmd.Parameters.AddWithValue("EmployeeId", leavesRequests.EmployeeId);
                        cmd.Parameters.AddWithValue("LeaveTypeId", leavesRequests.LeaveTypeId);
                        cmd.Parameters.AddWithValue("FromDate", leavesRequests.FromDate);
                        cmd.Parameters.AddWithValue("ToDate", leavesRequests.ToDate);
                        cmd.Parameters.AddWithValue("Reason", leavesRequests.Reason);
                        cmd.Parameters.AddWithValue("Status", leavesRequests.Status);
                        leavesRequests.CreatedDate = DateTime.Now;
                        cmd.Parameters.AddWithValue("@CreatedDate", leavesRequests.CreatedDate);
                        int Result = cmd.ExecuteNonQuery();
                         return Result > 0;
                    }
                }

            }
            catch(Exception)
            {
                throw;
            }
            return false;
        }

        public List<LeavesRequestModel> LeaveRequestList(int employeeId)
        {
            List<LeavesRequestModel> leavesRequests = new List<LeavesRequestModel>();

            using (SqlConnection con = _dbhelper.GetConnection())
            {
                con.Open();

                string query = @"
        SELECT
            L.LeaveRequestId,
            L.EmployeeId,
            L.LeaveTypeId,
            LT.LeaveTypeName,
            L.FromDate,
            L.ToDate,
            L.Reason,
            L.Status,
            L.CreatedDate,
            E.Name
        FROM tbl_LeaveRequests L
        INNER JOIN tbl_Employees E
            ON L.EmployeeId = E.EmployeeId
        INNER JOIN tbl_LeaveType LT
            ON L.LeaveTypeId = LT.LeaveTypeId
        WHERE L.EmployeeId = @EmployeeId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            leavesRequests.Add(new LeavesRequestModel()
                            {
                                Name = Convert.ToString(reader["Name"]),
                                LeaveRequestId = Convert.ToInt32(reader["LeaveRequestId"]),
                                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                                LeaveTypeId = Convert.ToInt32(reader["LeaveTypeId"]),
                                LeaveTypeName = Convert.ToString(reader["LeaveTypeName"]),
                                FromDate = Convert.ToDateTime(reader["FromDate"]),
                                ToDate = Convert.ToDateTime(reader["ToDate"]),
                                Reason = Convert.ToString(reader["Reason"]),
                                Status = Convert.ToString(reader["Status"]),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            });
                        }
                    }
                }
            }

            return leavesRequests;
        }
        public List<LeavesRequestModel> LeaveRequestList()
        {
            List<LeavesRequestModel> leavesRequests = new List<LeavesRequestModel>();

            using (SqlConnection con = _dbhelper.GetConnection())
            {
                con.Open();

                string query = @"
        SELECT
            L.LeaveRequestId,
            L.EmployeeId,
            L.LeaveTypeId,
            LT.LeaveTypeName,
            L.FromDate,
            L.ToDate,
            L.Reason,
            L.Status,
            L.CreatedDate,
            E.Name
        FROM tbl_LeaveRequests L
        INNER JOIN tbl_Employees E
            ON L.EmployeeId = E.EmployeeId
        INNER JOIN tbl_LeaveType LT
            ON L.LeaveTypeId = LT.LeaveTypeId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        leavesRequests.Add(new LeavesRequestModel()
                        {
                            Name = Convert.ToString(reader["Name"]),
                            LeaveRequestId = Convert.ToInt32(reader["LeaveRequestId"]),
                            EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                            LeaveTypeId = Convert.ToInt32(reader["LeaveTypeId"]),
                            LeaveTypeName = Convert.ToString(reader["LeaveTypeName"]),
                            FromDate = Convert.ToDateTime(reader["FromDate"]),
                            ToDate = Convert.ToDateTime(reader["ToDate"]),
                            Reason = Convert.ToString(reader["Reason"]),
                            Status = Convert.ToString(reader["Status"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                        });
                    }
                }
            }

            return leavesRequests;
        }
        public bool UpdateLeaveStatus(int leaveRequestId, string status)
        {
            using (SqlConnection con = _dbhelper.GetConnection())
            {
                con.Open();

                string query = @"UPDATE tbl_LeaveRequests
                         SET Status = @Status
                         WHERE LeaveRequestId = @LeaveRequestId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public int GetUsedLeaves(int employeeId)
        {
            using (SqlConnection con = _dbhelper.GetConnection())
            {
                con.Open();

                string query = @"
        SELECT ISNULL(
        SUM(DATEDIFF(DAY, FromDate, ToDate) + 1),0)
        FROM tbl_LeaveRequests
        WHERE EmployeeId = @EmployeeId
        AND Status IN ('Approved','Pending')";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetMonthlyLeaves(int employeeId)
        {
            using (SqlConnection con = _dbhelper.GetConnection())
            {
                con.Open();

                string query = @"SELECT ISNULL(
                        SUM(DATEDIFF(DAY, FromDate, ToDate) + 1),0)
                        FROM tbl_LeaveRequests
                        WHERE EmployeeId=@EmployeeId
                        AND MONTH(FromDate)=MONTH(GETDATE())
                        AND YEAR(FromDate)=YEAR(GETDATE())
                        AND Status IN ('Pending','Approved')";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetYearlyLeaves(int employeeId)
        {
            using (SqlConnection con = _dbhelper.GetConnection())
            {
                con.Open();

                string query = @"SELECT ISNULL(
                        SUM(DATEDIFF(DAY, FromDate, ToDate) + 1),0)
                        FROM tbl_LeaveRequests
                        WHERE EmployeeId=@EmployeeId
                        AND YEAR(FromDate)=YEAR(GETDATE())
                        AND Status IN ('Pending','Approved')";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}
