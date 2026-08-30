using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DTOS.Response
{
    public class DepartmentResponseDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<DepartmentDoctor> Doctors { get; set; }
    }
}
