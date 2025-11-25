using System.ComponentModel.DataAnnotations;

namespace BE.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Device fingerprint for token binding
        /// </summary>
        public string? DeviceFingerprint { get; set; }
    }
}

