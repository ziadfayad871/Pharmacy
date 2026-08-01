namespace Pharmacy.Models
{
    public class ReportsIndexViewModel
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal Profit { get; set; }
        public int SalesCount { get; set; }
        public int PurchasesCount { get; set; }
        public int LowStockCount { get; set; }
        public int ExpiredCount { get; set; }
    }

    public class SalesReportViewModel
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public decimal TotalRevenue { get; set; }
        public int InvoiceCount { get; set; }
        public int ItemsSold { get; set; }
        public decimal AverageInvoice { get; set; }
        public IReadOnlyList<SalesReportRow> Sales { get; set; } = Array.Empty<SalesReportRow>();
        public IReadOnlyList<TopMedicineRow> TopMedicines { get; set; } = Array.Empty<TopMedicineRow>();
        public IReadOnlyList<ReportChartPoint> ChartPoints { get; set; } = Array.Empty<ReportChartPoint>();
    }

    public class SalesReportRow
    {
        public int InvoiceId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
    }

    public class PurchasesReportViewModel
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public decimal TotalAmount { get; set; }
        public int InvoiceCount { get; set; }
        public int ItemsPurchased { get; set; }
        public IReadOnlyList<PurchasesReportRow> Purchases { get; set; } = Array.Empty<PurchasesReportRow>();
        public IReadOnlyList<SupplierPurchaseRow> BySupplier { get; set; } = Array.Empty<SupplierPurchaseRow>();
    }

    public class PurchasesReportRow
    {
        public int InvoiceId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
    }

    public class SupplierPurchaseRow
    {
        public string SupplierName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Total { get; set; }
    }

    public class InventoryReportViewModel
    {
        public int TotalItems { get; set; }
        public decimal StockValue { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public IReadOnlyList<InventoryReportRow> Items { get; set; } = Array.Empty<InventoryReportRow>();
    }

    public class InventoryReportRow
    {
        public int MedicineId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public int Minimum { get; set; }
        public decimal Price { get; set; }
        public decimal StockValue { get; set; }
        public string Status { get; set; } = "Ok";
    }

    public class ExpiryReportViewModel
    {
        public IReadOnlyList<ExpiryReportRow> Expired { get; set; } = Array.Empty<ExpiryReportRow>();
        public IReadOnlyList<ExpiryReportRow> ExpiringSoon { get; set; } = Array.Empty<ExpiryReportRow>();
        public IReadOnlyList<ExpiryReportRow> Valid { get; set; } = Array.Empty<ExpiryReportRow>();
    }

    public class ExpiryReportRow
    {
        public int MedicineId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime ExpiryDate { get; set; }
    }

    public class TopMedicinesReportViewModel
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public IReadOnlyList<TopMedicineRow> ByQuantity { get; set; } = Array.Empty<TopMedicineRow>();
        public IReadOnlyList<TopMedicineRow> ByRevenue { get; set; } = Array.Empty<TopMedicineRow>();
    }

    public class TopMedicineRow
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class ReportChartPoint
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }
}
