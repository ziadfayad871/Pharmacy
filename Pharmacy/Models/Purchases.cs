using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Pharmacy.Models
{
    public class Purchases
    {
        //Id
        public int Id { get; set; }
        // SupplierId
        public int SupplierId { get; set; }
        // Date
        public DateTime Date { get; set; }
        // TotalAmount
        public decimal TotalAmount { get; set; }
        // related PurchaseDetails
        public ICollection<PurchaseDetails> PurchaseDetails { get; set; } = new List<PurchaseDetails>();
        public Suppliers Supplier { get; set; }

    }
}
