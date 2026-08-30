using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IDoctorServices
    {
        Task<DoctorResponseDTO> CreateDoctor(DoctorRequestDTO requestDTO);
        Task<IEnumerable<DoctorResponseDTO>> GetAllDoctors();
        Task<DoctorResponseDTO> GetDoctorById(int id);
        Task UpdateDoctor(int id, DoctorRequestDTO requestDTO);
        Task DeleteDoctor(int id);
    }
}
