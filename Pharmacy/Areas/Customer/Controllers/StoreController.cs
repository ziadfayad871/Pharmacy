using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Data;

namespace Pharmacy.Areas.Customer.Controllers
{
    [Area("Customer")]
    [AllowAnonymous]
    public class StoreController : Controller
    {
        private readonly PharmacyDbContext _context;

        public StoreController(PharmacyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var medicines = _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .Where(m => m.StockQuantity > 0)
                .OrderBy(m => m.Name)
                .ToList();

            return View(medicines);
        }
    }
}
