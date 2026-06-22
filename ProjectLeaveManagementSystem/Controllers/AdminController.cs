using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProjectLeaveManagementSystem.Models;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Services.Implementations;
using ProjectLeaveManagementSystem.Services.Interfaces;
using System.Linq.Expressions;

namespace ProjectLeaveManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly IEmployeeService _employeeService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly ILeaveRequestService _leaveRequestService;
        public AdminController(IDepartmentService departmentService,IEmployeeService employeeService, ILeaveTypeService leaveTypeService, ILeaveRequestService leaveRequestService)
        {
            _departmentService = departmentService;
            _employeeService = employeeService;
            _leaveTypeService = leaveTypeService;
            _leaveRequestService = leaveRequestService;
        }
        public IActionResult Dashboard()
        {
            if (Request.Cookies["UserId"]==null)
            {
                return RedirectToAction("Login", "Auth");
            }
            return View();
        }
        public IActionResult Departments()
        {
            List<DepartmentModel> departments = new List<DepartmentModel>();
            departments = _departmentService.DepartmentList();
            return View(departments);
        }
        [HttpPost]
        public IActionResult Departments(DepartmentModel model)
        {
            try
            {
                bool result = _departmentService.AddDepartment(model);
                if(result)
                {
                    TempData["Message"] = "Department Added Successfully";
                    return RedirectToAction("Departments", "Admin");
                }

            }
            catch(Exception ex)
            {
                TempData["Error"] = "Something went Wrong" + ex.Message;
            }
            return RedirectToAction("Departments", "Admin");
        }

        public IActionResult Employees()
        {

            List<EmployeeModel> employees = new List<EmployeeModel>();
            employees = _employeeService.EmployeeList();
            ViewBag.DepartmentList = _departmentService.DepartmentList();

            return View(employees);
        }
        [HttpPost]
         public IActionResult Employees(EmployeeModel model)
        {
            try
            {
                bool res = _employeeService.AddEmployee(model);
                if(res)
                {
                    TempData["Message"] = "Employee Added Successfully";
                    return RedirectToAction("Employees", "Admin");
                }
                
            }
            catch(Exception ex)
            {
                TempData["Error"] = "Something went wrong" + ex.Message;
            }
            return RedirectToAction("Employees", "Admin");
        }
        public IActionResult LeaveType()
        {
            List<LeaveTypeModel> leaveTypes = new List<LeaveTypeModel>();
            leaveTypes = _leaveTypeService.LeaveTypeList();
            ViewBag.LeaveTypeList = _leaveTypeService.LeaveTypeList();
            return View(leaveTypes);
        }
        [HttpPost]
        public IActionResult LeaveType(LeaveTypeModel leaveType)
        {
            try
            {
                bool result = _leaveTypeService.AddLeaveType(leaveType);
                if(result)
                {
                    TempData["Message"] = "Leave Type Added Successfully";
                    return RedirectToAction("LeaveType", "Admin");
                }


            }
            catch(Exception ex)
            {
                TempData["Error"] = "Something went wrong" + ex.Message;
            }
            return RedirectToAction("LeaveType", "Admin");
        }

        public IActionResult DeleteDepartment(int id)
        {
            bool result = _departmentService.DeleteDepartment(id);

            if (result)
            {
                TempData["Message"] = "Department Deleted Successfully";
            }
            else
            {
                TempData["Error"] = "Department Not Found";
            }

            return RedirectToAction("Departments");
        }
        public IActionResult LeaveRequests()
        {
            var data = _leaveRequestService.LeaveRequestList();
            return View(data);
        }
        public IActionResult ApproveLeave(int id)
        {
            bool result = _leaveRequestService.UpdateLeaveStatus(id, "Approved");

            if (result)
            {
                TempData["Message"] = "Leave Approved Successfully";
            }

            return RedirectToAction("LeaveRequests");
        }

        public IActionResult RejectLeave(int id)
        {
            bool result = _leaveRequestService.UpdateLeaveStatus(id, "Rejected");

            if (result)
            {
                TempData["Message"] = "Leave Rejected Successfully";
            }

            return RedirectToAction("LeaveRequests");
        }

    }
}
