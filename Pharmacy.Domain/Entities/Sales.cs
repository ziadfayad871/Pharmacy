namespace Pharmacy.Domain.Entities
{
    public class Sales
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }

        public string Status { get; set; } = SaleStatuses.Pending;

        public string PaymentMethod { get; set; } = PaymentMethods.Cash;

        public string? ShippingAddress { get; set; }

        public string? Notes { get; set; }

        public ICollection<SaleDetails> SaleDetails { get; set; } = new List<SaleDetails>();
        public Customers Customer { get; set; }
    }

    public static class SaleStatuses
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Shipped = "Shipped";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        public static readonly string[] All = [Pending, Confirmed, Shipped, Completed, Cancelled];
    }

    public static class PaymentMethods
    {
        public const string Cash = "Cash";
        public const string Card = "Card";
        public const string Wallet = "Wallet";

        public static readonly string[] All = [Cash, Card, Wallet];
    }
}
