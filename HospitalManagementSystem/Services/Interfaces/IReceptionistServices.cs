using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IReceptionistServices
    {
        Task<ReceptionistResponseDTO> CreateReceptionist(ReceptionistRequestDTO requestDTO);
        Task<IEnumerable<ReceptionistResponseDTO>> GetReceptionists();
        Task<ReceptionistResponseDTO> GetReceptionistById(int id);
        Task DeleteReceptionist(int id);
    }
}
