using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.Interfaces
{
    public interface IReceptionistRepo
    {
        Task<Receptionist> CreateReceptionistAsync(Receptionist receptionist);
        Task<IEnumerable<Receptionist>> GetReceptionistsAsync();
        Task<Receptionist?> GetReceptionistByIdAsync(int id);
        Task UpdateReceptionistAsync(Receptionist receptionist);
        Task DeleteReceptionistAsync(int id);
    }
}
