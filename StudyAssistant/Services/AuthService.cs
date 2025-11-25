using System;
using System.Threading.Tasks;
using BE.DTOs.Auth;
using BE.Helpers;
using BE.Models;
using BE.Models.Auth;
using BE.Repositories.Interfaces;
using BE.Services.Interfaces;

namespace BE.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly JwtSettings _jwtSettings;

        // Brute force protection settings
        private const int MaxFailedAttemptsPerEmail = 5;
        private const int MaxFailedAttemptsPerIp = 10;
        private const int LockoutMinutes = 15;

        public AuthService(
            IAuthRepository authRepository,
            JwtTokenGenerator jwtTokenGenerator,
            JwtSettings jwtSettings)
        {
            _authRepository = authRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
            _jwtSettings = jwtSettings;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, string ipAddress, string? userAgent)
        {
            // Check if user already exists
            var existingUser = await _authRepository.GetUserByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("User with this email already exists");
            }

            // Validate password strength (basic validation, you can enhance this)
            if (registerDto.Password.Length < 8)
            {
                throw new InvalidOperationException("Password must be at least 8 characters long");
            }

            // Create new user
            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = PasswordHasher.HashPassword(registerDto.Password),
                FullName = registerDto.FullName,
                Role = "User", // Default role
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _authRepository.CreateUserAsync(user);

            // Log successful registration as login attempt
            await _authRepository.CreateLoginAttemptAsync(new LoginAttempt
            {
                Email = user.Email,
                IpAddress = ipAddress,
                IsSuccessful = true,
                AttemptedAt = DateTime.UtcNow,
                UserAgent = userAgent
            });

            // Generate tokens
            return await GenerateAuthResponse(user, ipAddress, userAgent, registerDto.Email);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto, string ipAddress, string? userAgent)
        {
            // Check brute force protection
            await CheckBruteForceProtectionAsync(loginDto.Email, ipAddress);

            // Get user
            var user = await _authRepository.GetUserByEmailAsync(loginDto.Email);

            // Verify credentials
            if (user == null || !PasswordHasher.VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                // Log failed attempt
                await _authRepository.CreateLoginAttemptAsync(new LoginAttempt
                {
                    Email = loginDto.Email,
                    IpAddress = ipAddress,
                    IsSuccessful = false,
                    AttemptedAt = DateTime.UtcNow,
                    UserAgent = userAgent,
                    FailureReason = "Invalid credentials"
                });

                throw new UnauthorizedAccessException("Invalid email or password");
            }

            // Check if user is active
            if (user.Status != "Active")
            {
                await _authRepository.CreateLoginAttemptAsync(new LoginAttempt
                {
                    Email = loginDto.Email,
                    IpAddress = ipAddress,
                    IsSuccessful = false,
                    AttemptedAt = DateTime.UtcNow,
                    UserAgent = userAgent,
                    FailureReason = "Account inactive"
                });

                throw new UnauthorizedAccessException("Your account is not active");
            }

            // Log successful attempt
            await _authRepository.CreateLoginAttemptAsync(new LoginAttempt
            {
                Email = loginDto.Email,
                IpAddress = ipAddress,
                IsSuccessful = true,
                AttemptedAt = DateTime.UtcNow,
                UserAgent = userAgent
            });

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _authRepository.UpdateUserAsync(user);

            // Generate tokens
            return await GenerateAuthResponse(user, ipAddress, userAgent, loginDto.DeviceFingerprint);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto refreshTokenDto, string ipAddress, string? userAgent)
        {
            // Hash the provided token
            var tokenHash = PasswordHasher.HashToken(refreshTokenDto.RefreshToken);

            // Get refresh token from database
            var storedToken = await _authRepository.GetRefreshTokenByHashAsync(tokenHash);

            if (storedToken == null)
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }

            // Validate token binding
            if (!string.IsNullOrEmpty(storedToken.DeviceFingerprint) &&
                storedToken.DeviceFingerprint != refreshTokenDto.DeviceFingerprint)
            {
                // Potential token theft - revoke all user tokens
                await _authRepository.RevokeAllUserTokensAsync(storedToken.UserId);
                throw new UnauthorizedAccessException("Token binding validation failed. All tokens have been revoked.");
            }

            // Check if token is active
            if (!storedToken.IsActive)
            {
                // Token reuse detected - possible replay attack
                if (storedToken.IsUsed && storedToken.ReplacedByTokenId.HasValue)
                {
                    // Revoke the entire token chain
                    await _authRepository.RevokeAllUserTokensAsync(storedToken.UserId);
                    throw new UnauthorizedAccessException("Token reuse detected. All tokens have been revoked.");
                }

                throw new UnauthorizedAccessException("Refresh token is not active");
            }

            // Mark current token as used (Token Rotation)
            storedToken.IsUsed = true;
            await _authRepository.UpdateRefreshTokenAsync(storedToken);

            // Generate new tokens
            var authResponse = await GenerateAuthResponse(
                storedToken.User,
                ipAddress,
                userAgent,
                refreshTokenDto.DeviceFingerprint
            );

            // Update the replaced token reference
            storedToken.ReplacedByTokenId = (await _authRepository.GetRefreshTokenByHashAsync(
                PasswordHasher.HashToken(authResponse.RefreshToken)))?.Id;
            await _authRepository.UpdateRefreshTokenAsync(storedToken);

            return authResponse;
        }

        public async Task RevokeTokenAsync(RevokeTokenDto revokeTokenDto)
        {
            var tokenHash = PasswordHasher.HashToken(revokeTokenDto.RefreshToken);
            var token = await _authRepository.GetRefreshTokenByHashAsync(tokenHash);

            if (token == null)
            {
                throw new InvalidOperationException("Token not found");
            }

            if (!token.IsActive)
            {
                throw new InvalidOperationException("Token is not active");
            }

            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            await _authRepository.UpdateRefreshTokenAsync(token);
        }

        public async Task RevokeAllUserTokensAsync(int userId)
        {
            await _authRepository.RevokeAllUserTokensAsync(userId);
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _authRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            // Verify current password
            if (!PasswordHasher.VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Current password is incorrect");
            }

            // Validate new password
            if (changePasswordDto.NewPassword.Length < 8)
            {
                throw new InvalidOperationException("Password must be at least 8 characters long");
            }

            // Update password
            user.PasswordHash = PasswordHasher.HashPassword(changePasswordDto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _authRepository.UpdateUserAsync(user);

            // Revoke all existing tokens (force re-login)
            await _authRepository.RevokeAllUserTokensAsync(userId);
        }

        public async Task<bool> ValidateAccessTokenAsync(string token)
        {
            var principal = _jwtTokenGenerator.ValidateToken(token);
            return principal != null;
        }

        // Private helper methods

        private async Task<AuthResponseDto> GenerateAuthResponse(
            User user,
            string ipAddress,
            string? userAgent,
            string? deviceFingerprint)
        {
            // Generate access token
            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);

            // Generate refresh token
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();
            var refreshTokenHash = PasswordHasher.HashToken(refreshToken);

            // Store refresh token in database
            var storedRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = refreshTokenHash,
                DeviceFingerprint = deviceFingerprint,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            };

            await _authRepository.CreateRefreshTokenAsync(storedRefreshToken);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                User = new UserInfoDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = user.Role,
                    AvatarUrl = user.AvatarUrl
                }
            };
        }

        private async Task CheckBruteForceProtectionAsync(string email, string ipAddress)
        {
            var lockoutTime = DateTime.UtcNow.AddMinutes(-LockoutMinutes);

            // Check failed attempts by email
            var failedEmailAttempts = await _authRepository.GetFailedLoginAttemptsCountAsync(email, lockoutTime);
            if (failedEmailAttempts >= MaxFailedAttemptsPerEmail)
            {
                throw new InvalidOperationException(
                    $"Too many failed login attempts. Please try again after {LockoutMinutes} minutes.");
            }

            // Check failed attempts by IP
            var failedIpAttempts = await _authRepository.GetFailedLoginAttemptsByIpCountAsync(ipAddress, lockoutTime);
            if (failedIpAttempts >= MaxFailedAttemptsPerIp)
            {
                throw new InvalidOperationException(
                    $"Too many failed login attempts from this IP. Please try again after {LockoutMinutes} minutes.");
            }
        }
    }
}

