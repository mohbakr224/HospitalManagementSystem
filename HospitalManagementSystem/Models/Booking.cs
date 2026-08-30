using System;
using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; }
        public string? Notes { get; set; }
        public MedicalRecord? MedicalRecord { get; set; }

    }
}
