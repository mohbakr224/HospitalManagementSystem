using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IUserServices
    {
        Task<IEnumerable<UserResponseDTO>> GetUsersAsync();
        Task<UserResponseDTO> GetUsersByidAsync(int id);
        Task<UserResponseDTO>CreateUser(UserRequestDTO userRequestDTO);
        Task UpdateUser(int id, UserRequestDTO userRequestDTO);
        Task DeleteUser(int id);
    }
}
