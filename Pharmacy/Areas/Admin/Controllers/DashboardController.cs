using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Data;
using Pharmacy.Models;
using System.Diagnostics;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly PharmacyDbContext _context;

        public DashboardController(PharmacyDbContext context)
        {
            _context = context;
        }

        // dashboard

        public IActionResult Index()
        {
            ViewBag.TotalMedicines = _context.Medicines.Count();
            ViewBag.AvailableMedicines = _context.Medicines.Count(m => m.StockQuantity > 0);
            ViewBag.LowStockCount = _context.Medicines.Count(m => m.StockQuantity <= m.MinimumStock);
            ViewBag.TotalCustomers = _context.Customers.Count();
            ViewBag.LowStockMedicines = _context.Medicines
                .AsNoTracking()
                .Where(m => m.StockQuantity <= m.MinimumStock)
                .OrderBy(m => m.StockQuantity)
                .Take(5)
                .ToList();

            return View();
        }

        













        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
