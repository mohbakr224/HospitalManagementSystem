using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repository
{
    public class UserRepo : IUserRepo
    {
        private readonly ApplicationDbContext _context;

        public UserRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateuserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }

        public async Task DeleteUserAsync(int id)
        {
            var u = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (u == null) throw new NullReferenceException("User not found.");
            _context.Users.Remove(u);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetTaskAsyncByEmailAsync(string email)
        {
            return await _context.Users
                           .Include(u => u.Doctor)
                           .Include(u => u.Patient)
                           .Include(u => u.Receptionist)
                           .Include(u => u.Admin)
                           .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetuserByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Doctor)
                .Include(u => u.Patient)
                .Include(u => u.Receptionist)
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
