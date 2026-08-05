using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly IRepository<Employees> _employeesRepo;

        public EmployeesController(IRepository<Employees> employeesRepo)
        {
            _employeesRepo = employeesRepo;
        }

        public IActionResult Index()
        {
            var employees = _employeesRepo.GetAll().OrderByDescending(e => e.IsActive).ThenByDescending(e => e.Id);
            return View(employees);
        }

        public IActionResult Details(int id)
        {
            var employee = _employeesRepo.GetById(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Employees { HireDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employees employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            try
            {
                employee.CreatedAt = DateTime.Now;
                _employeesRepo.Add(employee);
                _employeesRepo.Save();
                TempData["Message"] = "تمت إضافة الموظف بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(employee);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _employeesRepo.GetById(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Employees employee)
        {
            if (id != employee.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(employee);

            try
            {
                var existing = _employeesRepo.GetById(id);
                if (existing == null)
                    return NotFound();

                existing.Name = employee.Name.Trim();
                existing.Phone = string.IsNullOrWhiteSpace(employee.Phone) ? null : employee.Phone.Trim();
                existing.Email = string.IsNullOrWhiteSpace(employee.Email) ? null : employee.Email.Trim();
                existing.Position = employee.Position.Trim();
                existing.Salary = employee.Salary;
                existing.HireDate = employee.HireDate;
                existing.IsActive = employee.IsActive;

                _employeesRepo.Update(existing);
                _employeesRepo.Save();
                TempData["Message"] = "تم تحديث بيانات الموظف بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(employee);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            var employee = _employeesRepo.GetById(id);
            if (employee == null)
                return NotFound();

            employee.IsActive = !employee.IsActive;
            _employeesRepo.Update(employee);
            _employeesRepo.Save();

            TempData["Message"] = employee.IsActive
                ? "تم تفعيل الموظف بنجاح."
                : "تم إيقاف الموظف بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _employeesRepo.GetById(id);
            if (employee == null)
                return NotFound();

            _employeesRepo.DeleteById(employee);
            _employeesRepo.Save();
            TempData["Message"] = "تم حذف الموظف بنجاح.";
            return RedirectToAction(nameof(Index));
        }
    }
}
