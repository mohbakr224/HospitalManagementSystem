using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminResponseDTO> CreateAdmin(AdminRequestDTO requestDTO);
        Task<IEnumerable<AdminResponseDTO>> GetAdmins();
        Task<AdminResponseDTO?> GetAdminsbyId(int adminId);
        Task DeleteAdmin(int id);
    }
}
