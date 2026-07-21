using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Areas.Customer.Controllers
{
    [Area("Customer")]
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly PharmacyDbContext _context;

        public HomeController(PharmacyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var medicines = _context.Medicines
                .Take(8)
                .ToList();

            ViewBag.Categories = _context.Categories.ToList();

            return View(medicines);
        }

        public IActionResult Search(string name)
        {
            var medicines = _context.Medicines
                .Where(m => m.Name.Contains(name))
                .ToList();

            return View("Index", medicines);
        }
        // click on category and show products in that category

        public async Task<IActionResult> Category(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Medicines)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);


        }
        public IActionResult Details(int id)
        {
            var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View(medicine);
        }
            
        









        }
    }
