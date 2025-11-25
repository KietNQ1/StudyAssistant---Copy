using System.Threading.Tasks;
using BE.DTOs.Auth;

namespace BE.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, string ipAddress, string? userAgent);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto, string ipAddress, string? userAgent);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto refreshTokenDto, string ipAddress, string? userAgent);
        Task RevokeTokenAsync(RevokeTokenDto revokeTokenDto);
        Task RevokeAllUserTokensAsync(int userId);
        Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
        Task<bool> ValidateAccessTokenAsync(string token);
    }
}

