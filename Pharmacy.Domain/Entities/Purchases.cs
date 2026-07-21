namespace Pharmacy.Domain.Entities
{
    public class Purchases
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<PurchaseDetails> PurchaseDetails { get; set; } = new List<PurchaseDetails>();
        public Suppliers Supplier { get; set; }
    }
}
