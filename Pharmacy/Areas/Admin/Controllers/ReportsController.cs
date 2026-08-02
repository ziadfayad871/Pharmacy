using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Models;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly PharmacyDbContext _context;

        public ReportsController(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalRevenue = await _context.Sales.SumAsync(s => (decimal?)s.TotalAmount) ?? 0;
            var totalPurchases = await _context.Purchases.SumAsync(p => (decimal?)p.TotalAmount) ?? 0;

            var model = new ReportsIndexViewModel
            {
                TotalRevenue = totalRevenue,
                TotalPurchases = totalPurchases,
                Profit = totalRevenue - totalPurchases,
                SalesCount = await _context.Sales.CountAsync(),
                PurchasesCount = await _context.Purchases.CountAsync(),
                LowStockCount = await _context.Medicines.CountAsync(m => m.StockQuantity <= m.MinimumStock),
                ExpiredCount = await _context.Medicines.CountAsync(m => m.ExpiryDate < DateTime.Today)
            };

            return View(model);
        }

        public async Task<IActionResult> Sales(DateTime? from, DateTime? to)
        {
            var query = _context.Sales.AsNoTracking();

            if (from.HasValue)
                query = query.Where(s => s.Date >= from.Value);
            if (to.HasValue)
                query = query.Where(s => s.Date.Date <= to.Value);

            var sales = await query
                .Include(s => s.Customer)
                .OrderByDescending(s => s.Date)
                .ToListAsync();

            var saleIds = sales.Select(s => s.Id).ToList();
            var details = saleIds.Count > 0
                ? await _context.SaleDetails.AsNoTracking()
                    .Where(sd => saleIds.Contains(sd.SaleId))
                    .Include(sd => sd.Medicine)
                    .ToListAsync()
                : new List<Domain.Entities.SaleDetails>();

            var topMedicines = details
                .GroupBy(sd => sd.MedicineId)
                .Select(g => new TopMedicineRow
                {
                    MedicineId = g.Key,
                    MedicineName = g.First().Medicine?.Name ?? "-",
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(m => m.Quantity)
                .Take(10)
                .ToList();

            var chartPoints = sales
                .GroupBy(s => s.Date.Date)
                .OrderBy(g => g.Key)
                .Select(g => new ReportChartPoint
                {
                    Label = g.Key.ToString("MM/dd"),
                    Value = g.Sum(s => s.TotalAmount)
                })
                .ToList();

            var model = new SalesReportViewModel
            {
                From = from,
                To = to,
                TotalRevenue = sales.Sum(s => s.TotalAmount),
                InvoiceCount = sales.Count,
                ItemsSold = details.Sum(sd => sd.Quantity),
                AverageInvoice = sales.Count > 0 ? sales.Average(s => s.TotalAmount) : 0,
                Sales = sales.Select(s => new SalesReportRow
                {
                    InvoiceId = s.Id,
                    CustomerName = s.Customer?.Name ?? "عميل نقدي",
                    Total = s.TotalAmount,
                    Date = s.Date
                }).ToList(),
                TopMedicines = topMedicines,
                ChartPoints = chartPoints
            };

            return View(model);
        }

        public async Task<IActionResult> Purchases(DateTime? from, DateTime? to)
        {
            IQueryable<Domain.Entities.Purchases> query = _context.Purchases.AsNoTracking().Include(p => p.Supplier);

            if (from.HasValue)
                query = query.Where(p => p.Date >= from.Value);
            if (to.HasValue)
                query = query.Where(p => p.Date.Date <= to.Value);

            var purchases = await query
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            var purchaseIds = purchases.Select(p => p.Id).ToList();
            var details = purchaseIds.Count > 0
                ? await _context.PurchaseDetails.AsNoTracking()
                    .Where(pd => purchaseIds.Contains(pd.PurchaseId))
                    .ToListAsync()
                : new List<Domain.Entities.PurchaseDetails>();

            var bySupplier = purchases
                .GroupBy(p => p.Supplier?.Name ?? "-")
                .Select(g => new SupplierPurchaseRow
                {
                    SupplierName = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(p => p.TotalAmount)
                })
                .OrderByDescending(s => s.Total)
                .ToList();

            var model = new PurchasesReportViewModel
            {
                From = from,
                To = to,
                TotalAmount = purchases.Sum(p => p.TotalAmount),
                InvoiceCount = purchases.Count,
                ItemsPurchased = details.Sum(pd => pd.Quantity),
                Purchases = purchases.Select(p => new PurchasesReportRow
                {
                    InvoiceId = p.Id,
                    SupplierName = p.Supplier?.Name ?? "-",
                    Total = p.TotalAmount,
                    Date = p.Date
                }).ToList(),
                BySupplier = bySupplier
            };

            return View(model);
        }

        public async Task<IActionResult> Inventory()
        {
            var medicines = await _context.Medicines.AsNoTracking().ToListAsync();

            var items = medicines
                .Select(m => new InventoryReportRow
                {
                    MedicineId = m.Id,
                    Name = m.Name,
                    Stock = m.StockQuantity,
                    Minimum = m.MinimumStock,
                    Price = m.Price,
                    StockValue = m.StockQuantity * m.PurchasePrice,
                    Status = m.StockQuantity <= 0 ? "Out" : (m.StockQuantity <= m.MinimumStock ? "Low" : "Ok")
                })
                .OrderBy(r => r.Stock)
                .ToList();

            var model = new InventoryReportViewModel
            {
                TotalItems = medicines.Count,
                StockValue = medicines.Sum(m => m.StockQuantity * m.PurchasePrice),
                LowStockCount = items.Count(r => r.Status == "Low"),
                OutOfStockCount = items.Count(r => r.Status == "Out"),
                Items = items
            };

            return View(model);
        }

        public async Task<IActionResult> Expired()
        {
            var today = DateTime.Today;
            var medicines = await _context.Medicines.AsNoTracking().ToListAsync();

            ExpiryReportRow Map(Domain.Entities.Medicines m) => new ExpiryReportRow
            {
                MedicineId = m.Id,
                Name = m.Name,
                Stock = m.StockQuantity,
                ExpiryDate = m.ExpiryDate
            };

            var model = new ExpiryReportViewModel
            {
                Expired = medicines.Where(m => m.ExpiryDate < today).Select(Map).OrderBy(m => m.ExpiryDate).ToList(),
                ExpiringSoon = medicines.Where(m => m.ExpiryDate >= today && m.ExpiryDate <= today.AddDays(30)).Select(Map).OrderBy(m => m.ExpiryDate).ToList(),
                Valid = medicines.Where(m => m.ExpiryDate > today.AddDays(30)).Select(Map).OrderBy(m => m.ExpiryDate).ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> TopMedicines(DateTime? from, DateTime? to)
        {
            var saleQuery = _context.Sales.AsNoTracking();

            if (from.HasValue)
                saleQuery = saleQuery.Where(s => s.Date >= from.Value);
            if (to.HasValue)
                saleQuery = saleQuery.Where(s => s.Date.Date <= to.Value);

            var saleIds = await saleQuery.Select(s => s.Id).ToListAsync();

            var details = saleIds.Count > 0
                ? await _context.SaleDetails.AsNoTracking()
                    .Where(sd => saleIds.Contains(sd.SaleId))
                    .Include(sd => sd.Medicine)
                    .ToListAsync()
                : new List<Domain.Entities.SaleDetails>();

            var grouped = details
                .GroupBy(sd => sd.MedicineId)
                .Select(g => new TopMedicineRow
                {
                    MedicineId = g.Key,
                    MedicineName = g.First().Medicine?.Name ?? "-",
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .ToList();

            var model = new TopMedicinesReportViewModel
            {
                From = from,
                To = to,
                ByQuantity = grouped.OrderByDescending(m => m.Quantity).Take(10).ToList(),
                ByRevenue = grouped.OrderByDescending(m => m.Revenue).Take(10).ToList()
            };

            return View(model);
        }
    }
}
