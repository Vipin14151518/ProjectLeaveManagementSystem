using ProjectLeaveManagementSystem.Models;

namespace ProjectLeaveManagementSystem.Repository.Interfaces
{
    public interface IDepartmentRepository
    {
        public bool AddDepartment(DepartmentModel model);

        public List<DepartmentModel> DepartmentList();
        public bool DeleteDepartment(int departmentId);
    }
}
