using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BE.Data;
using BE.Models;
using BE.Models.Auth;
using BE.Repositories.Interfaces;

namespace BE.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _context;

        public AuthRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // User operations
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task UpdateUserAsync(User user)
        {
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        // Refresh Token operations
        public async Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
            return refreshToken;
        }

        public async Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        }

        public async Task<RefreshToken?> GetRefreshTokenByIdAsync(int tokenId)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Id == tokenId);
        }

        public async Task UpdateRefreshTokenAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAllUserTokensAsync(int userId)
        {
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && !rt.IsRevoked)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task CleanupExpiredTokensAsync()
        {
            var expiredTokens = await _context.RefreshTokens
                .Where(rt => rt.ExpiresAt < DateTime.UtcNow || rt.IsRevoked)
                .Where(rt => rt.CreatedAt < DateTime.UtcNow.AddDays(-30)) // Keep for 30 days for audit
                .ToListAsync();

            _context.RefreshTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync();
        }

        // Login Attempt operations
        public async Task<LoginAttempt> CreateLoginAttemptAsync(LoginAttempt attempt)
        {
            _context.LoginAttempts.Add(attempt);
            await _context.SaveChangesAsync();
            return attempt;
        }

        public async Task<int> GetFailedLoginAttemptsCountAsync(string email, DateTime since)
        {
            return await _context.LoginAttempts
                .Where(la => la.Email.ToLower() == email.ToLower())
                .Where(la => !la.IsSuccessful)
                .Where(la => la.AttemptedAt >= since)
                .CountAsync();
        }

        public async Task<int> GetFailedLoginAttemptsByIpCountAsync(string ipAddress, DateTime since)
        {
            return await _context.LoginAttempts
                .Where(la => la.IpAddress == ipAddress)
                .Where(la => !la.IsSuccessful)
                .Where(la => la.AttemptedAt >= since)
                .CountAsync();
        }

        public async Task<DateTime?> GetLastSuccessfulLoginAsync(string email)
        {
            var lastLogin = await _context.LoginAttempts
                .Where(la => la.Email.ToLower() == email.ToLower())
                .Where(la => la.IsSuccessful)
                .OrderByDescending(la => la.AttemptedAt)
                .FirstOrDefaultAsync();

            return lastLogin?.AttemptedAt;
        }
    }
}

