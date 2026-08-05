using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SuppliersController : Controller
    {
        private readonly IRepository<Suppliers> _services;
        private readonly INotificationService _notificationService;
        public SuppliersController(IRepository<Suppliers> services, INotificationService notificationService)
        {
            _services = services;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var suppliers = _services.GetAll().OrderByDescending(s => s.Id);
            return View(suppliers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Suppliers suppliers)
        {
            if (!ModelState.IsValid)
                return View(suppliers);

            _services.Add(suppliers);
            _services.Save();
            _notificationService.Send("مورد جديد", $"تم إضافة المورد {suppliers.Name}");
            TempData["Message"] = "تم إضافة المورد بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var suppliers = _services.GetById(id);
            if (suppliers == null)
                return NotFound();

            return View(suppliers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Suppliers suppliers)
        {
            if (id != suppliers.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(suppliers);

            _services.Update(suppliers);
            _services.Save();
            _notificationService.Send("تحديث مورد", $"تم تحديث المورد {suppliers.Name}");
            TempData["Message"] = "تم تحديث المورد بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var suppliers = _services.GetById(id);
            if (suppliers == null)
                return NotFound();

            _services.DeleteById(suppliers);
            _services.Save();
            _notificationService.Send("حذف مورد", $"تم حذف المورد {suppliers.Name}");
            TempData["Message"] = "تم حذف المورد بنجاح.";
            return RedirectToAction(nameof(Index));
        }
    }
}
