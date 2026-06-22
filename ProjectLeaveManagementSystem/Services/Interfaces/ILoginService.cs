using ProjectLeaveManagementSystem.Models.CommanModel;

namespace ProjectLeaveManagementSystem.Services.Interfaces
{
    public interface ILoginService
    {
        public EmployeeModel Login(LoginModel model);
    }
}
