using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.DTOS.Response
{
    public class BookingResponseDTO
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}
