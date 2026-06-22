using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Services.Interfaces
{
    public interface IEmployeeService
    {
        public bool AddEmployee(EmployeeModel model);
        public List<EmployeeModel> EmployeeList();
    }
}
