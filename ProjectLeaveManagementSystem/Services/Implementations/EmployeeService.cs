using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Services.Implementations
{
    public class EmployeeService:IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public bool AddEmployee(EmployeeModel model)
        {
            return _employeeRepository.AddEmployee(model);
        }
        public List<EmployeeModel> EmployeeList()
        {
            return _employeeRepository.EmployeeList();
        }
    }
}
