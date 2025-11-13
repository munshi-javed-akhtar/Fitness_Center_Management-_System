using System;

namespace FitnessCenter.Core.Entities
{
    /// <summary>
    /// Represents a JWT refresh token for long-lived user sessions.
    /// Refresh tokens are stored server-side and rotated on each use.
    /// </summary>
    public class RefreshToken
    {
        public int Id { get; set; }

        /// <summary>
        /// The user ID (Identity user ID) this refresh token belongs to.
        /// </summary>
        public string UserId { get; set; } = null!;

        /// <summary>
        /// The actual refresh token (random string, 64+ chars).
        /// </summary>
        public string Token { get; set; } = null!;

        /// <summary>
        /// When this refresh token expires (typically 7 days from issue).
        /// </summary>
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// When this token was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Whether this token has been revoked (invalidated).
        /// </summary>
        public bool IsRevoked { get; set; }

        /// <summary>
        /// If revoked, the date of revocation.
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// IP address or user agent for audit purposes (optional).
        /// </summary>
        public string? IssuedFromIp { get; set; }
    }
}
