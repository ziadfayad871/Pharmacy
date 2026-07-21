namespace Pharmacy.Domain.Entities
{
    public class PurchaseDetails
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public Purchases Purchases { get; set; }
        public Medicines Medicine { get; set; }
    }
}
