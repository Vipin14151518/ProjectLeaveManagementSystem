using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Services.Implementations
{
    public class LeaveRequestService:ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository)
        {
            _leaveRequestRepository = leaveRequestRepository;
        }

        public bool AddLeaveRequest(LeavesRequestModel leavesRequests)
        {
            return _leaveRequestRepository.AddLeaveRequest(leavesRequests);
        }

        public List<LeavesRequestModel> LeaveRequestList(int employeeId)
        {
            return _leaveRequestRepository.LeaveRequestList(employeeId);
        }
        public List<LeavesRequestModel> LeaveRequestList()
        {
            return _leaveRequestRepository.LeaveRequestList();
        }
        public bool UpdateLeaveStatus(int leaveRequestId, string status)
        {
            return _leaveRequestRepository.UpdateLeaveStatus(leaveRequestId, status);
        }

        public int GetUsedLeaves(int employeeId)
        {
            return _leaveRequestRepository.GetUsedLeaves(employeeId);
        }
        public int GetMonthlyLeaves(int employeeId)
        {
            return _leaveRequestRepository.GetMonthlyLeaves(employeeId);
        }

        public int GetYearlyLeaves(int employeeId)
        {
            return _leaveRequestRepository.GetYearlyLeaves(employeeId);
        }




    }
}
