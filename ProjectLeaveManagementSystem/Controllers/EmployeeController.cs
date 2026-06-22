using Microsoft.AspNetCore.Mvc;
using ProjectLeaveManagementSystem.Models.CommanModel;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ILeaveRequestService _leaveRequestService;
        private readonly ILeaveTypeService _leaveTypeService;
        public EmployeeController(ILeaveRequestService leaveRequestService , ILeaveTypeService leaveTypeService)
        {
            _leaveRequestService = leaveRequestService;
            _leaveTypeService = leaveTypeService;
        }
        public IActionResult Dashboard()
        {

            if (Request.Cookies["RoleName"] != "Employee")
            {
                return RedirectToAction("Login", "Auth");
            }
            return View();
        }
        public IActionResult LeaveRequest()
        {
            List<LeavesRequestModel> leavesRequests = new List<LeavesRequestModel>();
            int employeeId = Convert.ToInt32(Request.Cookies["UserId"]);

            leavesRequests = _leaveRequestService.LeaveRequestList(employeeId);
            ViewBag.LeaveRequestList = _leaveRequestService.LeaveRequestList(employeeId);

            ViewBag.LeaveTypeList = _leaveTypeService.LeaveTypeList();
            return View(leavesRequests);
        }
        [HttpPost]
        public IActionResult LeaveRequest(LeavesRequestModel leavesRequests)
        {
            try
            {
                leavesRequests.EmployeeId =
            Convert.ToInt32(Request.Cookies["UserId"]);
                leavesRequests.Status = "Pending";
                int monthlyLeaves =
    _leaveRequestService.GetMonthlyLeaves(leavesRequests.EmployeeId);

                int yearlyLeaves =
                    _leaveRequestService.GetYearlyLeaves(leavesRequests.EmployeeId);

                int requestedLeaves =
                    (leavesRequests.ToDate - leavesRequests.FromDate).Days + 1;

                // Monthly Limit Check (2 Days)
                if ((monthlyLeaves + requestedLeaves) > 2)
                {
                    TempData["Error"] =
                        $"You can take maximum 2 leaves in a month.";

                    return RedirectToAction("LeaveRequest");
                }

                // Yearly Limit Check (12 Days)
                if ((yearlyLeaves + requestedLeaves) > 12)
                {
                    TempData["Error"] =
                        $"You can take maximum 12 leaves in a year.";

                    return RedirectToAction("LeaveRequest");
                }

                bool Result = _leaveRequestService.AddLeaveRequest(leavesRequests);

                if (Result)
                {
                    TempData["Message"] = "Leave Request Apply Successfully";
                    return RedirectToAction("LeaveRequest", "Employee");
                }
            }
            catch(Exception ex)
            {
                TempData["Error"] = "Something went wrong" + ex.Message;
            }
            return RedirectToAction("LeaveRequest", "Employee");

        }
    }
}
