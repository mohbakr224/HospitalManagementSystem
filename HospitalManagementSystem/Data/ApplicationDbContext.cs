using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Receptionist> Receptionists { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<DoctorSchedules> DoctorSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(d => d.id);
                entity.Property(d => d.name).IsRequired();
                entity.Property(d => d.description);
                entity.Property(d => d.yearsOfExperience);
                entity.Property(d => d.consultationFee);
                entity.Property(d => d.gender);

                entity.HasOne(d => d.department)
                    .WithMany(dep => dep.Doctors)
                    .HasForeignKey(d => d.departmentid)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(d => d.Bookings)
                    .WithOne(a => a.Doctor)
                    .HasForeignKey(a => a.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(d => d.Schedules)
                    .WithOne(s => s.doctor)
                    .HasForeignKey(s => s.DoctorId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(d => d.MedicalRecords)
                    .WithOne(m => m.Doctor)
                    .HasForeignKey(m => m.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.User)
                    .WithOne(u => u.Doctor)
                    .HasForeignKey<Doctor>(d => d.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired();
                entity.Property(p => p.Address);
                entity.Property(p => p.Gender);
                entity.Property(p => p.Phone);
                entity.Property(p => p.DateOfBirth);

                entity.HasMany(p => p.MedicalRecords)
                    .WithOne(m => m.Patient)
                    .HasForeignKey(m => m.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.Bookings)
                    .WithOne(ap => ap.Patient)
                    .HasForeignKey(ap => ap.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.User)
                    .WithOne(u => u.Patient)
                    .HasForeignKey<Patient>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Receptionist>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.HasOne(r => r.User)
                    .WithOne(u => u.Receptionist)
                    .HasForeignKey<Receptionist>(r => r.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasOne(a => a.User)
                    .WithOne(u => u.Admin)
                    .HasForeignKey<Admin>(a => a.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Password).IsRequired();
                entity.Property(u => u.Email);
                entity.Property(u => u.Role);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.CreatedAt);
                entity.Property(b => b.BookingDate);
                entity.Property(b => b.Status);
                entity.Property(b => b.Notes);

                entity.HasOne(b => b.Doctor)
                    .WithMany(d => d.Bookings)
                    .HasForeignKey(b => b.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Patient)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(b => b.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MedicalRecord>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Diagnosis).IsRequired();
                entity.Property(m => m.Symptoms).IsRequired();
                entity.Property(m => m.Notes);
                entity.Property(m => m.CreatedAt);

                entity.HasOne(m => m.Patient)
                    .WithMany(p => p.MedicalRecords)
                    .HasForeignKey(m => m.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Doctor)
                    .WithMany(d => d.MedicalRecords)
                    .HasForeignKey(m => m.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Booking)
                    .WithOne(b => b.MedicalRecord)
                    .HasForeignKey<MedicalRecord>(m => m.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
            });



            modelBuilder.Entity<DoctorSchedules>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.HasOne(s => s.doctor)
                    .WithMany(d => d.Schedules)
                    .HasForeignKey(s => s.DoctorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(dep => dep.Id);
                entity.Property(dep => dep.Name).IsRequired();
                entity.Property(dep => dep.Description);
            });
        }


    }
}
