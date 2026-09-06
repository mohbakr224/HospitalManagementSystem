using HospitalManagementSystem.Enums;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DTOS.Response
{
    public class DoctorResponseDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string? Description { get; set; }
        public int YearsOfExperience { get; set; }
        public int ConsultationFee { get; set; }
        public ICollection<BookingDoctorDTO> Bookings { get; set; }
        public ICollection<DoctorSchedulesDTO> Schedules { get; set; }  
        public Gender gender { get; set; }
}   }
