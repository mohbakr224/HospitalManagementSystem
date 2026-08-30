using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.Interfaces
{
    public interface IAdminRepo
    {
        Task<Admin> CreateAdminAsync(Admin admin);
        Task<IEnumerable<Admin>> GetAdminsAsync();
        Task<Admin> GetAdminByIdAsync(int id);
        Task DeleteAdminAsync(int id);
    }
}
