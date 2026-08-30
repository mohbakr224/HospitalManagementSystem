using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.DTOS.Request
{
    public class PatientUpdateRequestDTO
    {
        public required string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
}
