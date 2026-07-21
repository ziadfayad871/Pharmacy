namespace Pharmacy.Domain.Entities
{
    public class InventoryLogs
    {
        public int Id { get; set; }
        public int MedicineId { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
    }
}
