using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IMedicalRecordServices
    {
        Task<MedicalRecordResponseDTO> CreateMedicalRecord(MedicalRecordRequestDTO requestDTO);
        Task<IEnumerable<MedicalRecordResponseDTO>> GetMedicalRecords();
        Task<MedicalRecordResponseDTO> GetMedicalRecordById(int id);
        Task UpdateMedicalRecord(int id, MedicalRecordRequestDTO requestDTO);
        Task DeleteMedicalRecord(int id);
    }
}
