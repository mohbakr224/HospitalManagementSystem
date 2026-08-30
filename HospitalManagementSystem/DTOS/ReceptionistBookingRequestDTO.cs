namespace HospitalManagementSystem.DTOS
{
    public class ReceptionistBookingRequestDTO
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime BookingDate { get; set; }
        public string? Notes { get; set; }
    }
}
