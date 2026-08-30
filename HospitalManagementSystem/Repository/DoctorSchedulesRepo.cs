using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository
{
    public class DoctorSchedulesRepo : IDoctorSchedulesRepo
    {
        private readonly ApplicationDbContext _context;

        public DoctorSchedulesRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DoctorSchedules> CreateDoctorSchedules(DoctorSchedules doctorSchedules)
        {
            _context.DoctorSchedules.Add(doctorSchedules);
            await _context.SaveChangesAsync();
            return doctorSchedules;
        }

        public async Task DeleteDoctorScheduleAsync(int id)
        {
            var s = await _context.DoctorSchedules.FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) throw new NullReferenceException("Schedule not found.");
            _context.DoctorSchedules.Remove(s);
            await _context.SaveChangesAsync();
        }

        public async Task<DoctorSchedules?> GetDoctorScheduleByIDAsync(int id)
        {
            return await _context.DoctorSchedules.Include(x => x.doctor).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<DoctorSchedules>> GetDoctorSchedulesAsync()
        {
            return await _context.DoctorSchedules.Include(x => x.doctor).ToListAsync();
        }

        public async Task UpdateDoctorScheduleAsync(DoctorSchedules doctorSchedules)
        {
            _context.DoctorSchedules.Update(doctorSchedules);
            await _context.SaveChangesAsync();
        }
    }
}
