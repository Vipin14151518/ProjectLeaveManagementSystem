using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Repository.Interfaces;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Services.Implementations
{
    public class LoginService:ILoginService
    {
        private readonly ILoginRepository _loginrepo;
        public LoginService(ILoginRepository loginrepo)
        {
            _loginrepo = loginrepo;   
        }

        public EmployeeModel Login(LoginModel model)
        {
            return _loginrepo.Login(model);
        }
    }
}
