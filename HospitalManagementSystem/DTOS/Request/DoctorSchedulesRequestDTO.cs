namespace HospitalManagementSystem.DTOS.Request
{
    public class DoctorSchedulesRequestDTO
    {
        public int DoctorId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
    }
}
