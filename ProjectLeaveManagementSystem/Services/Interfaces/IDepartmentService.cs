using ProjectLeaveManagementSystem.Models;

namespace ProjectLeaveManagementSystem.Services.Interfaces
{
    public interface IDepartmentService
    {
        public bool AddDepartment(DepartmentModel model);
        public List<DepartmentModel> DepartmentList();
        bool DeleteDepartment(int departmentId);
    }
}
