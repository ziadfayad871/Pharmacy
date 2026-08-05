using System;

namespace Pharmacy.Domain.Entities
{
    public class PendingPayments
    {
        public int Id { get; set; }
        public string StripeSessionId { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string CartJson { get; set; } = "[]";
        public decimal AmountTotal { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ProcessedAt { get; set; }
    }
}
