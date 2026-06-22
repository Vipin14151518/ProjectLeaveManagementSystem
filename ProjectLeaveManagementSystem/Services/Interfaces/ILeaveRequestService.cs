using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Services.Interfaces
{
    public interface ILeaveRequestService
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
