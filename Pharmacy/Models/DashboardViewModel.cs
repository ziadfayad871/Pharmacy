using Pharmacy.Domain.Entities;

namespace Pharmacy.Models
{
    public class DashboardViewModel
    {
        public int TotalMedicines { get; set; }
        public int AvailableMedicines { get; set; }
        public int LowStockCount { get; set; }
        public decimal Revenue { get; set; }
        public int UnreadNotifications { get; set; }
        public int UnreadMessages { get; set; }
        public IReadOnlyList<DashboardMonthlySales> MonthlySales { get; set; } = Array.Empty<DashboardMonthlySales>();
        public IReadOnlyList<DashboardCategoryCount> CategoryCounts { get; set; } = Array.Empty<DashboardCategoryCount>();
        public IReadOnlyList<DashboardSaleRow> LatestSales { get; set; } = Array.Empty<DashboardSaleRow>();
        public IReadOnlyList<Medicines> LowStockMedicines { get; set; } = Array.Empty<Medicines>();
        public IReadOnlyList<Notifications> Notifications { get; set; } = Array.Empty<Notifications>();
        public IReadOnlyList<ChatMessage> Messages { get; set; } = Array.Empty<ChatMessage>();
    }

    public class DashboardMonthlySales
    {
        public string Month { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class DashboardCategoryCount
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class DashboardSaleRow
    {
        public int InvoiceId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
    }
}
