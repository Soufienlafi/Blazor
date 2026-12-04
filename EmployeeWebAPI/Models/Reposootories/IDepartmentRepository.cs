using MesClasses;

namespace EmployeeWebAPI.Models.Reposootories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department> GetDepartment(int departmentId);
    }
}
