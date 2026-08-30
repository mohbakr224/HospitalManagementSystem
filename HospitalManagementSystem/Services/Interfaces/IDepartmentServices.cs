using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IDepartmentServices
    {
        Task<DepartmentResponseDTO> CreateDepartment(DepartmentRequestDTO requestDTO);

        Task UpdateDepartment(int id, DepartmentRequestDTO requestDTO);

        Task DeleteDepartment(int id);

        Task<DepartmentResponseDTO> GetDepartmentById(int id);

        Task<IEnumerable<DepartmentResponseDTO>> GetAllDepartments();
    }
}