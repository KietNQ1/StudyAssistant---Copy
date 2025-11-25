using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Auth
{
    public class RefreshTokenDto
    {
        [Required(ErrorMessage = "Refresh token is required")]
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>
        /// Device fingerprint for token binding validation
        /// </summary>
        public string? DeviceFingerprint { get; set; }
    }
}

