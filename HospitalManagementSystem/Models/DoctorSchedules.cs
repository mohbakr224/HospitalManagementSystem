namespace HospitalManagementSystem.Models
{
    public class DoctorSchedules
    {
        public int  Id{ get; set; }
        public int DoctorId { get; set; }
        public Doctor doctor { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
    }
}