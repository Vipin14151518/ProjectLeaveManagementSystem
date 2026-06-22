using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Repository.Interfaces
{
    public interface ILoginRepository
    {
        public EmployeeModel Login(LoginModel model);
    }
}
