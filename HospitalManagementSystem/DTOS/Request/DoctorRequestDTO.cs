using HospitalManagementSystem.Enums;
using System.Globalization;

namespace HospitalManagementSystem.DTOS.Request
{
    public class DoctorRequestDTO
    {

        public string Email { get; set; }

        public required string Password { get; set; }
        public required string Name { get; set; }
        public int DepartmentId { get; set; }
        public string? Description { get; set; }
        public int YearsOfExperience { get; set; }
        public int ConsultationFee { get; set; }
        public Gender gender { get; set; }
    }
}
