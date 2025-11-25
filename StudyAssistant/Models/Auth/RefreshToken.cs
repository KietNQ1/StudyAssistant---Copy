using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Models.Auth
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        /// <summary>
        /// Hashed refresh token (using SHA256)
        /// </summary>
        [Required]
        [MaxLength(512)]
        public string TokenHash { get; set; } = string.Empty;

        /// <summary>
        /// Device/Client fingerprint for token binding
        /// </summary>
        [MaxLength(256)]
        public string? DeviceFingerprint { get; set; }

        /// <summary>
        /// IP Address when token was created
        /// </summary>
        [MaxLength(45)] // IPv6 max length
        public string? IpAddress { get; set; }

        /// <summary>
        /// User Agent string
        /// </summary>
        [MaxLength(500)]
        public string? UserAgent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Token used (for rotation detection)
        /// </summary>
        public bool IsUsed { get; set; } = false;

        /// <summary>
        /// Token revoked manually
        /// </summary>
        public bool IsRevoked { get; set; } = false;

        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// New token ID created when this token was rotated
        /// </summary>
        public int? ReplacedByTokenId { get; set; }

        public bool IsActive => !IsRevoked && !IsUsed && DateTime.UtcNow < ExpiresAt;
    }
}

