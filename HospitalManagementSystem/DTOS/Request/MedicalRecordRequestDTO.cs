namespace HospitalManagementSystem.DTOS.Request
{
    public class MedicalRecordRequestDTO
    {
        public int BookingId { get; set; }

        public required string Diagnosis { get; set; }

        public required string Symptoms { get; set; }

        public string? Notes { get; set; }
    }
}