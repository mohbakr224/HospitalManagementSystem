namespace HospitalManagementSystem.DTOS.Request
{
    public class BookingRequestDTO
    {
        public int DoctorId { get; set; }
        public DateTime BookingDate { get; set; }
        public string? Notes { get; set; }
    }
}
