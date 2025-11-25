using System.Drawing.Printing;
using BE.Data;
using BE.Models;
using BE.Repositories.Interfaces;
using Microsoft.AspNetCore.Components.Sections;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<User> AddAsync(User user)
        {
           _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await GetByIdAsyn(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
           return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsyn(int id)
        {
            var user =await _context.Users.FirstOrDefaultAsync(x => x.Id ==id);
            return user;
        }

        public async Task<bool> UpdateUser(User user)
        {
            var ExistUser = await _context.Users.FirstOrDefaultAsync(x => x.Id==user.Id);
            if (ExistUser == null) { 
             return false;           
            }
            ExistUser.FullName = user.FullName;
            ExistUser.PasswordHash = user.PasswordHash;
            ExistUser.Email = user.Email;
            ExistUser.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

        return true;
            
        }
    }
}
