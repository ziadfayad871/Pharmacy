using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly INotificationService _notificationService;

        public CustomersController(ICustomerRepository customerRepo, INotificationService notificationService)
        {
            _customerRepo = customerRepo;
            _notificationService = notificationService;
        }

        public IActionResult Index(string search)
        {
            var customers = string.IsNullOrWhiteSpace(search)
                ? _customerRepo.GetAll()
                : _customerRepo.GetCustomersByName(search);
            ViewData["Search"] = search;
            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customers customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            _customerRepo.Add(customer);
            _customerRepo.Save();
            _notificationService.Send("عميل جديد", $"تم إضافة العميل {customer.Name}");
            TempData["Message"] = "تم إضافة العميل بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = _customerRepo.GetById(id);
            if (customer == null)
                return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Customers customer)
        {
            if (id != customer.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(customer);

            _customerRepo.Update(customer);
            _customerRepo.Save();
            _notificationService.Send("تحديث عميل", $"تم تحديث العميل {customer.Name}");
            TempData["Message"] = "تم تحديث العميل بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = _customerRepo.GetById(id);
            if (customer == null)
                return NotFound();

            _customerRepo.DeleteById(customer);
            _customerRepo.Save();
            _notificationService.Send("حذف عميل", $"تم حذف العميل {customer.Name}");
            TempData["Message"] = "تم حذف العميل بنجاح.";
            return RedirectToAction(nameof(Index));
        }
    }
}
