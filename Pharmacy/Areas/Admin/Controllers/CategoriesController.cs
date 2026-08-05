using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly IRepository<Categories> _categoryRepository;
        private readonly INotificationService _notificationService;
        public CategoriesController(IRepository<Categories> categoryRepository, INotificationService notificationService)
        {
            _categoryRepository = categoryRepository;
            _notificationService = notificationService;
        }
        // GET: Admin/Categories
        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAll().OrderByDescending(c => c.Id);
            return View(categories);
        }
        public IActionResult Details(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Medicines ??= new List<Medicines>();
            return View(category);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Categories category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _categoryRepository.Add(category);
            _categoryRepository.Save();
            _notificationService.Send("تصنيف جديد", $"تم إضافة التصنيف {category.Name}");

            return RedirectToAction(nameof(Index));
        }
        // ------------------
        [HttpGet]
        // GET: Admin/Categories/Edit/5
        public IActionResult Edit(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        // POST: Admin/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Categories category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            _categoryRepository.Update(category);
            _categoryRepository.Save();
            _notificationService.Send("تحديث تصنيف", $"تم تحديث التصنيف {category.Name}");

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
                return NotFound();

            _categoryRepository.DeleteById(category);
            _categoryRepository.Save();
            _notificationService.Send("حذف تصنيف", $"تم حذف التصنيف {category.Name}");
            TempData["Message"] = "تم حذف التصنيف بنجاح.";
            return RedirectToAction(nameof(Index));
        }
    }
}

