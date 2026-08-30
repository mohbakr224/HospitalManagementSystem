using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository
{
    public class AdminRepo : IAdminRepo
    {
        private readonly ApplicationDbContext _context;

        public AdminRepo(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<Admin> CreateAdminAsync(Admin admin)
        {
            _context.Admins.Add(admin);

            await _context.SaveChangesAsync();

            return admin;
        }

        public async Task DeleteAdminAsync(int id)
        {
            Admin? admin = await _context.Admins
                .FirstOrDefaultAsync(x => x.Id == id);

            if (admin == null)
            {
                throw new NullReferenceException("Admin not found.");
            }

            _context.Admins.Remove(admin);

            await _context.SaveChangesAsync();
        }

        public async Task<Admin?> GetAdminByIdAsync(int id)
        {
            return await _context.Admins
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Admin>> GetAdminsAsync()
        {
            return await _context.Admins.ToListAsync();
        }
    }
}