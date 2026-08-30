using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DTOS
{
    public class DepartmentDoctor
    {
        public class DepartmentDoctorDTO
        {
            public int Id { get; set; }     
            public string Name { get; set; }
            public int YearsOfExperience { get; set; }
            public decimal ConsultationFee { get; set; }
        }
    }
}
