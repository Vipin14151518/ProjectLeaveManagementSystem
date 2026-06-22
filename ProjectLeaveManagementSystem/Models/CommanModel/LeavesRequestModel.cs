namespace ProjectLeaveManagementSystem.Models.CommanModel
{
    public class LeavesRequestModel
    {

        public string? Name { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }

        public string? LeaveTypeName { get; set; }
        public int LeaveRequestId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime  ToDate { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        
    }
}
