using System;
using System.ComponentModel.DataAnnotations;

namespace BE.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        public string? FullName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Role { get; set; } 
        public string? SubscriptionTier { get; set; } // free/premium/enterprise
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        public string? Status { get; set; }
        public StudentProfile? StudentProfile { get; set; }
    }
}
