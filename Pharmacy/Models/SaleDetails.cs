namespace Pharmacy.Models
{
    public class SaleDetails
    {
       // Id
        public int Id { get; set; }
        // SaleId
        public int SaleId { get; set; }
        // MedicineId
        public int MedicineId { get; set; }
        // Quantity
        public int Quantity { get; set; }
        // UnitPrice
        public decimal UnitPrice { get; set; }
        // related Sale
        // Navigation Properties
        public Sales Sale { get; set; }

        public Medicines Medicine { get; set; }
    }
}
