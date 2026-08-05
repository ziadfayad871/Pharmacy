using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Models;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ManufacturersController : Controller
    {
        private readonly IRepository<Manufacturers> _manufRepo;
        private readonly INotificationService _notificationService;
        public ManufacturersController(IRepository<Manufacturers> manufRepo, INotificationService notificationService)
        {
            _manufRepo = manufRepo;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var manufacturers = _manufRepo.GetAll().OrderByDescending(m => m.Id);
            return View(manufacturers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Manufacturers manufacturer)
        {
            if (!ModelState.IsValid)
                return View(manufacturer);

            _manufRepo.Add(manufacturer);
            _manufRepo.Save();
            _notificationService.Send("مصنع جديد", $"تم إضافة المصنع {manufacturer.Name}");
            TempData["Message"] = "تم إضافة المصنع بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var manufacturer = _manufRepo.GetById(id);
            if (manufacturer == null)
                return NotFound();
            return View(manufacturer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Manufacturers manufacturer)
        {
            if (id != manufacturer.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(manufacturer);

            _manufRepo.Update(manufacturer);
            _manufRepo.Save();
            _notificationService.Send("تحديث مصنع", $"تم تحديث المصنع {manufacturer.Name}");
            TempData["Message"] = "تم تحديث المصنع بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var manufacturer = _manufRepo.GetById(id);
            if (manufacturer == null)
                return NotFound();

            _manufRepo.DeleteById(manufacturer);
            _manufRepo.Save();
            _notificationService.Send("حذف مصنع", $"تم حذف المصنع {manufacturer.Name}");
            TempData["Message"] = "تم حذف المصنع بنجاح.";
            return RedirectToAction(nameof(Index));
        }
    }
}
