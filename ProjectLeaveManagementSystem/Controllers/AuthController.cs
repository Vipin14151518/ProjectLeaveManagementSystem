using Microsoft.AspNetCore.Mvc;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Services.Implementations;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Controllers
{
    public class AuthController : Controller
    {

        private readonly ILoginService _loginService;
        public AuthController(ILoginService loginService)
        {
            _loginService=loginService;
        }
        public IActionResult Login()
        {
            if (Request.Cookies["RoleName"] == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            else if (Request.Cookies["RoleName"] == "Employee")
            {
                return RedirectToAction("Dashboard", "Employee");
            }

            else
            {

                return View();
            }
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            try
            {
                var user = _loginService.Login(model);

                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(2),
                    HttpOnly = true,
                    Secure = true,
                    IsEssential = true,
                };

                Response.Cookies.Append("UserId", user.EmployeeId.ToString(), options);
                Response.Cookies.Append("Name", user.Name, options);
                Response.Cookies.Append("RoleName", user.RoleName, options);


                if (user.RoleName == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else if (user.RoleName == "Employee")
                {
                    return RedirectToAction("Dashboard", "Employee");
                }

                else
                {
                    Console.WriteLine("Invalid credentials");
                }

            }

            catch (Exception ex)
            {
                TempData["Error"] = "Something went wrong: " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public IActionResult Logout()
        {

            Response.Cookies.Delete("FullName");
            Response.Cookies.Delete("RoleName");
            Response.Cookies.Delete("UserId");

            return RedirectToAction("Login", "Auth");
        }


    }
}
