using HospitalManagementSystem.Enums;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DTOS
{
    public class BookingDoctorDTO
    {
        public DateTime CreatedAt { get; set; }
        public DateTime BookingDate { get; set; }
        public string PatientName { get; set; }
        public BookingStatus Status { get; set; }
        public string? Notes { get; set; }
        public MedicalRecordSummaryDTO? MedicalRecord { get; set; }
    }
}
