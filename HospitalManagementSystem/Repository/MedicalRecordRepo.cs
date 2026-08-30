using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository
{
    public class MedicalRecordRepo : IMedicalRecordRepo
    {
        private readonly ApplicationDbContext _context;

        public MedicalRecordRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MedicalRecord> CreateMedicalRecordAsync(
            MedicalRecord medicalRecord)
        {
            _context.MedicalRecords.Add(medicalRecord);
            await _context.SaveChangesAsync();

            return medicalRecord;
        }

        public async Task DeleteMedicalRecordAsync(int id)
        {
            var rec = await _context.MedicalRecords
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rec == null)
                throw new NullReferenceException("Medical record not found.");

            _context.MedicalRecords.Remove(rec);

            await _context.SaveChangesAsync();
        }

        public async Task<MedicalRecord?> GetMedicalRecordByIDAsync(int id)
        {
            return await _context.MedicalRecords
                .Include(r => r.Patient)
                .Include(r => r.Doctor)
                .Include(r => r.Booking)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<MedicalRecord>> GetMedicalRecordsAsync()
        {
            return await _context.MedicalRecords
                .Include(r => r.Patient)
                .Include(r => r.Doctor)
                .Include(r => r.Booking)
                .ToListAsync();
        }

        public async Task<MedicalRecord?> GetMedicalRecordByBookingIdAsync(
            int bookingId)
        {
            return await _context.MedicalRecords
                .Include(r => r.Patient)
                .Include(r => r.Doctor)
                .Include(r => r.Booking)
                .FirstOrDefaultAsync(r => r.BookingId == bookingId);
        }

        public async Task UpdateMedicalRecordAsync(MedicalRecord record)
        {
            _context.MedicalRecords.Update(record);

            await _context.SaveChangesAsync();
        }
    }
}