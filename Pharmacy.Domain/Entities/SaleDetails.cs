namespace Pharmacy.Domain.Entities
{
    public class SaleDetails
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public Sales Sale { get; set; }
        public Medicines Medicine { get; set; }
    }
}
