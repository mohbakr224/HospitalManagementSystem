namespace HospitalManagementSystem.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public required string Diagnosis { get; set; }

        public required string Symptoms { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}