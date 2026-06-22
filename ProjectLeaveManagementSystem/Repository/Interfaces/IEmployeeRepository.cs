using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Repository.Interfaces
{
    public interface IEmployeeRepository
    {

        public bool AddEmployee(EmployeeModel model);
        public List<EmployeeModel> EmployeeList();
    }
}
