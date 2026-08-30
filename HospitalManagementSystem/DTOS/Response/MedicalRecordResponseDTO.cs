namespace HospitalManagementSystem.DTOS.Response
{
    public class MedicalRecordResponseDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string Diagnosis { get; set; }
        public string Symptoms { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
