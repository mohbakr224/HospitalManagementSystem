using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public required string name { get; set; }
        public int departmentid { get; set; }
        public Department department { get; set; }
        public string description { get; set; }
        public int yearsOfExperience{ get; set; }
        public int consultationFee { get; set; }
        public Gender gender { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<DoctorSchedules> Schedules { get; set; }
        public ICollection<MedicalRecord> MedicalRecords { get;set; }

    }
}
