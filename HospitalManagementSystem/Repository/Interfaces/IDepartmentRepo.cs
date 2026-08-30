using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.Interfaces
{
    public interface IDepartmentRepo
    {
        Task<Department> CreateDepartmentAsync(Department department);
        Task<IEnumerable<Department>> GetDepartmentsAsync();
        Task<Department?> GetDepartmentByIdAsync(int id);
        Task UpdateDepartmentsAsync(Department department);
        Task DeleteDepartmentAsync(int departmentId);
    }
}
