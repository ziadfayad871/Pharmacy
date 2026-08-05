using System;

namespace Pharmacy.Domain.Entities
{
    public class PasswordResetRequests
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string OtpHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UsedAt { get; set; }
    }
}
