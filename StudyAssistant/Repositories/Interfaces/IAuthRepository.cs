using System;
using System.Threading.Tasks;
using BE.Models.Auth;
using BE.Models;

namespace BE.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        // User operations
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int userId);
        Task<User> CreateUserAsync(User user);
        Task UpdateUserAsync(User user);

        // Refresh Token operations
        Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash);
        Task<RefreshToken?> GetRefreshTokenByIdAsync(int tokenId);
        Task UpdateRefreshTokenAsync(RefreshToken refreshToken);
        Task RevokeAllUserTokensAsync(int userId);
        Task CleanupExpiredTokensAsync();

        // Login Attempt operations (for brute force protection)
        Task<LoginAttempt> CreateLoginAttemptAsync(LoginAttempt attempt);
        Task<int> GetFailedLoginAttemptsCountAsync(string email, DateTime since);
        Task<int> GetFailedLoginAttemptsByIpCountAsync(string ipAddress, DateTime since);
        Task<DateTime?> GetLastSuccessfulLoginAsync(string email);
    }
}

