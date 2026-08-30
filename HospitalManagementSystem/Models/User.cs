namespace HospitalManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }="patient";
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
        public Receptionist? Receptionist { get; set; }
        public Admin? Admin { get; set; }

    }
}
