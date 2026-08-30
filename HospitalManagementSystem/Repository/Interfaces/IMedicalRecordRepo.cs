using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.Interfaces
{
    public interface IMedicalRecordRepo
    {
        Task<MedicalRecord> CreateMedicalRecordAsync(
            MedicalRecord medicalRecord);

        Task<MedicalRecord?> GetMedicalRecordByIDAsync(int id);

        Task<MedicalRecord?> GetMedicalRecordByBookingIdAsync(
            int bookingId);

        Task<IEnumerable<MedicalRecord>> GetMedicalRecordsAsync();

        Task UpdateMedicalRecordAsync(MedicalRecord record);

        Task DeleteMedicalRecordAsync(int id);
    }
}