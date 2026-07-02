namespace Pharmacy.Models
{
    public class PurchaseDetails
    {
        //Id
        public int Id { get; set; }
        // PurchaseId
        public int PurchaseId { get; set; }
        // MedicineId
        public int MedicineId { get; set; }
        // Quantity
        public int Quantity { get; set; }
        // UnitPrice
        public decimal UnitPrice { get; set; }
        // Navigation Properties
        public Purchases Purchases { get; set; }
                public Medicines Medicine { get; set; }

    }
}
