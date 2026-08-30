using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.DTOS.Response
{
    public class PatientResponseDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public ICollection<DepartmentPatientDTO> Bookings { get; set; }
    }
}
