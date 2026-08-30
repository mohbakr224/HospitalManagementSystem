namespace HospitalManagementSystem.DTOS.Response
{
    public class DoctorSchedulesResponseDTO
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
    }
}
