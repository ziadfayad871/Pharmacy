using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
            ViewBag.CartCount = GetCartCount();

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
            ViewBag.CartCount = GetCartCount();
            return View(medicine);
        }

        private int GetCartCount()
        {
            var json = HttpContext.Session.GetString("CustomerCart");
            if (string.IsNullOrEmpty(json))
                return 0;
            try
            {
                return System.Text.Json.JsonSerializer
                    .Deserialize<List<Pharmacy.Application.DTOs.CartItem>>(json)?
                    .Sum(c => c.Quantity) ?? 0;
            }
            catch
            {
                return 0;
            }
        }
            
        









        }
    }
