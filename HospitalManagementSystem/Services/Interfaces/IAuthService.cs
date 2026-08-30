using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IAuthService
    {
        public string GenerateToken(User user);
        Task<string> Login(LoginRequestDTO loginRequestDTO);

    }
}