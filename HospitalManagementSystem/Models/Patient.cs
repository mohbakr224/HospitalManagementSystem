using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public required string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public ICollection<MedicalRecord> MedicalRecords { get;set; }
        public ICollection<Booking> Bookings { get; set; }


    }
}