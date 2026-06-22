using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Services.Interfaces
{
    public interface ILeaveTypeService
    {

        public bool AddLeaveType(LeaveTypeModel leaveType);
        public List<LeaveTypeModel> LeaveTypeList();
    }
}
