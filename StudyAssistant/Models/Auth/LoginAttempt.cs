using System;
using System.ComponentModel.DataAnnotations;

namespace BE.Models.Auth
{
    public class LoginAttempt
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(45)] // IPv6 max length
        public string IpAddress { get; set; } = string.Empty;

        public bool IsSuccessful { get; set; }

        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        [MaxLength(255)]
        public string? FailureReason { get; set; }
    }
}

