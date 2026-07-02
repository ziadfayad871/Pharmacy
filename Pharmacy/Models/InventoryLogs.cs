namespace Pharmacy.Models
{
    public class InventoryLogs
    {
        // Id
        public int Id { get; set; }
        // MedicineId
        public int MedicineId { get; set; }
        // Type (In / Out)
        public string Type { get; set; }
        // Quantity
        public int Quantity { get; set; }
        // Date
        public DateTime Date { get; set; }
    }
}
