using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IPatientServices
    {
        Task<PatientResponseDTO> CreatePatient(PatientRequestDTO requestDTO);
        Task<IEnumerable<PatientResponseDTO>> GetPatients();
        Task<PatientResponseDTO> GetPatientById(int id);
        Task UpdatePatient(int id, PatientRequestDTO requestDTO);
        Task DeletePatient(int id);
    }
}
