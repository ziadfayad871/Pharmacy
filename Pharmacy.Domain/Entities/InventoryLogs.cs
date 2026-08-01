namespace Pharmacy.Domain.Entities
{
    public class InventoryLogs
    {
        public int Id { get; set; }

        public int MedicineId { get; set; }
        public Medicines Medicine { get; set; }

        public string Type { get; set; } = null!; // Purchase, Sale, Adjustment

        public int Quantity { get; set; }

        public int StockBefore { get; set; }

        public int StockAfter { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public string? Notes { get; set; }
    }
}