using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.Interfaces
{
    public interface IUserRepo
    {
        Task<User> CreateuserAsync(User user);
        Task<IEnumerable<User>> GetUsersAsync();
        Task<User?> GetuserByIdAsync(int id);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task<User?> GetTaskAsyncByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }
}
