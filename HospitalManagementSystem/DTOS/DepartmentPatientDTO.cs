using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.DTOS
{
    public class DepartmentPatientDTO
    
    {
     
            public DateTime CreatedAt { get; set; }
            public DateTime BookingDate { get; set; }
            public BookingStatus Status { get; set; }
            public string? Notes { get; set; }
            public MedicalRecordSummaryDTO? MedicalRecord { get; set; }
    }
}
