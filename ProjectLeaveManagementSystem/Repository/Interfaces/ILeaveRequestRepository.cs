using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Repository.Interfaces
{
    public interface ILeaveRequestRepository
    {

        public bool AddLeaveRequest(LeavesRequestModel leavesRequests);
        List<LeavesRequestModel> LeaveRequestList(int employeeId);
        List<LeavesRequestModel> LeaveRequestList();
        bool UpdateLeaveStatus(int leaveRequestId, string status);

        int GetUsedLeaves(int employeeId);
        int GetMonthlyLeaves(int employeeId);
        int GetYearlyLeaves(int employeeId);
    }
}
