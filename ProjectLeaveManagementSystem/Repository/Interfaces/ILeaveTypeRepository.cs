using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Repository.Interfaces
{
    public interface ILeaveTypeRepository
    {

        public bool AddLeaveType(LeaveTypeModel leaveType);
        public List<LeaveTypeModel> LeaveTypeList();
    }
}
