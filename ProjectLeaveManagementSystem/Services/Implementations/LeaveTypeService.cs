using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Services.Implementations
{
    public class LeaveTypeService:ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        public LeaveTypeService(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository;
        }
        public bool AddLeaveType(LeaveTypeModel leaveType)
        {
            return _leaveTypeRepository.AddLeaveType(leaveType);
        }
        public List<LeaveTypeModel> LeaveTypeList()
        {
            return _leaveTypeRepository.LeaveTypeList();
        }

    }
}
