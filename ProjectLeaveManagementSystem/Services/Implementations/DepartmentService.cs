using ProjectLeaveManagementSystem.Models;
using ProjectLeaveManagementSystem.Repository.Interfaces;
using ProjectLeaveManagementSystem.Services.Interfaces;

namespace ProjectLeaveManagementSystem.Services.Implementations
{
    public class DepartmentService:IDepartmentService
    {
        private readonly IDepartmentRepository _departmentrepo;
        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentrepo = departmentRepository;
        }
        public bool AddDepartment(DepartmentModel model)
        {
            return _departmentrepo.AddDepartment(model);
        }
        public List<DepartmentModel> DepartmentList()
        {
            return _departmentrepo.DepartmentList();
        }
        public bool DeleteDepartment(int departmentId)
        {
            return _departmentrepo.DeleteDepartment(departmentId);
        }


    }
}
