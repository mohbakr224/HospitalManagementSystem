using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository
{
    public class ReceptionistRepo : IReceptionistRepo
    {
        private readonly ApplicationDbContext _context;

        public ReceptionistRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Receptionist> CreateReceptionistAsync(Receptionist receptionist)
        {
            _context.Receptionists.Add(receptionist);
            await _context.SaveChangesAsync();
            return receptionist;
        }

        public async Task DeleteReceptionistAsync(int id)
        {
            var r = await _context.Receptionists.FirstOrDefaultAsync(x => x.Id == id);
            if (r == null) throw new NullReferenceException("Receptionist not found.");
            _context.Receptionists.Remove(r);
            await _context.SaveChangesAsync();
        }

        public async Task<Receptionist?> GetReceptionistByIdAsync(int id)
        {
            return await _context.Receptionists.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Receptionist>> GetReceptionistsAsync()
        {
            return await _context.Receptionists.Include(r => r.User).ToListAsync();
        }

        public async Task UpdateReceptionistAsync(Receptionist receptionist)
        {
            _context.Receptionists.Update(receptionist);
            await _context.SaveChangesAsync();
        }
    }
}
