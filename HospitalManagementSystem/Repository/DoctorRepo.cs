using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository
{
    public class DoctorRepo : IDoctorRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return doctor;
        }

        public async Task DeleteDoctorByIdAsync(int id)
        {
            var doc = await _context.Doctors
                .FirstOrDefaultAsync(d => d.id == id);

            if (doc == null)
                throw new Exception("Doctor not found.");

            _context.Doctors.Remove(doc);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _context.Doctors
                .Include(d => d.department)
                .Include(d => d.Schedules)
                .Include(d=>d.Bookings)
                .ThenInclude(d=>d.Patient)
                .Include(d=>d.Schedules)
                .Include(d=>d.MedicalRecords)
                .ToListAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.department)
                .Include(d => d.Schedules)
                .Include(d => d.Bookings)
                .Include(d => d.MedicalRecords)
                .FirstOrDefaultAsync(d => d.id == id);
        }

        public async Task UpdateDoctorAsync(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
        }
    }
}