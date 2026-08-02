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

        public IActionResult Search(string? name)
        {
            var query = _context.Medicines.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(m => m.Name.Contains(name) || m.scientificName.Contains(name));

            var medicines = query.Take(24).ToList();

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.CartCount = GetCartCount();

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
            return RedirectToAction("Details", "Shop", new { area = "Customer", id = id });
        }

        public IActionResult About()
        {
            ViewBag.CartCount = GetCartCount();
            return View();
        }

        public IActionResult Contact()
        {
            ViewBag.CartCount = GetCartCount();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string? name, string? email, string? subject, string? message)
        {
            ViewBag.CartCount = GetCartCount();
            TempData["Message"] = "تم استلام رسالتك بنجاح، سنتواصل معك قريباً.";
            return View();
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
