using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Models;
using Pharmacy.Application.Services;
using Pharmacy.Infrastructure.ExternalServices;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MedicinesController : Controller
    {
        private readonly IMedicineRepository _medicineRepository;
        private readonly MedicineService _medicineService;
        private readonly RxNavMedicineService _rxNavMedicineService;
        private readonly PharmacyDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly INotificationService _notificationService;

        public MedicinesController(
            IMedicineRepository medicineRepository,
            MedicineService medicineService,
            RxNavMedicineService rxNavMedicineService,
            PharmacyDbContext context,
            IWebHostEnvironment environment,
            INotificationService notificationService)
        {
            _medicineRepository = medicineRepository;
            _medicineService = medicineService;
            _rxNavMedicineService = rxNavMedicineService;
            _context = context;
            _environment = environment;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var medicines = _medicineRepository.GetAll().OrderByDescending(m => m.Id);
            return View("Medicines", medicines);
        }

        [HttpGet]
        public IActionResult Create()
        {
            PopulateMedicineLookups();
            return View("CreateMedicine", new Medicines
            {
                ExpiryDate = DateTime.Today.AddYears(1),
                Price = 0.01m,
                StockQuantity = 1
            });
        }

        [HttpGet]
        public IActionResult StockUpdate()
        {
            PopulateMedicineLookups();
            return View(new StockUpdateViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> SearchRxNav(string name, CancellationToken cancellationToken)
        {
            var results = await _rxNavMedicineService.SearchAsync(name, cancellationToken);
            return Json(results);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StockUpdate(StockUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateMedicineLookups(model.CategoryId, model.ManufacturerId);
                return View(model);
            }

            var normalizedName = model.Name.Trim();
            var existingMedicine = _context.Medicines
                .FirstOrDefault(m => m.Name.ToLower() == normalizedName.ToLower());

            if (existingMedicine == null)
            {
                var medicine = new Medicines
                {
                    Name = normalizedName,
                    scientificName = string.IsNullOrWhiteSpace(model.ScientificName)
                        ? normalizedName
                        : model.ScientificName.Trim(),
                    Description = BuildRxNavDescription(model),
                    Price = model.Price,
                    PurchasePrice = model.PurchasePrice,
                    StockQuantity = model.StockToAdd,
                    MinimumStock = model.MinimumStock,
                    ExpiryDate = model.ExpiryDate,
                    CategoryId = model.CategoryId,
                    ManufacturerId = model.ManufacturerId,
                    Image = string.Empty
                };

                _medicineService.AddMedicine(medicine);
                _notificationService.Send("دواء جديد", $"تم إضافة الدواء {normalizedName}");
                TempData["Message"] = "تم إضافة الدواء إلى المخزون بنجاح.";
            }
            else
            {
                existingMedicine.scientificName = string.IsNullOrWhiteSpace(model.ScientificName)
                    ? existingMedicine.scientificName
                    : model.ScientificName.Trim();
                existingMedicine.Description = BuildRxNavDescription(model);
                existingMedicine.Price = model.Price;
                existingMedicine.PurchasePrice = model.PurchasePrice;
                existingMedicine.StockQuantity += model.StockToAdd;
                existingMedicine.MinimumStock = model.MinimumStock;
                existingMedicine.ExpiryDate = model.ExpiryDate;
                existingMedicine.CategoryId = model.CategoryId;
                existingMedicine.ManufacturerId = model.ManufacturerId;

                _context.SaveChanges();
                _notificationService.Send("تحديث مخزون", $"تم تحديث مخزون الدواء {existingMedicine.Name}");
                TempData["Message"] = "تم تحديث مخزون الدواء بنجاح.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicines medicine, IFormFile? imageFile)
        {
            try
            {
                medicine.Image = await SaveMedicineImageAsync(imageFile);
                _medicineService.AddMedicine(medicine);

                _notificationService.Send("دواء جديد", $"تم إضافة الدواء {medicine.Name}");
                TempData["Message"] = "تم إضافة الدواء بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                PopulateMedicineLookups();
                return View("CreateMedicine", medicine);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var medicine = _medicineRepository.GetById(id);

            if (medicine == null)
                return NotFound();

            PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
            return View("EditMedicine", medicine);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Medicines medicine, IFormFile? imageFile)
        {
            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var oldImage = medicine.Image;
                    medicine.Image = await SaveMedicineImageAsync(imageFile);
                    DeleteMedicineImage(oldImage);
                }

                _medicineService.UpdateMedicine(medicine);

                _notificationService.Send("تحديث دواء", $"تم تحديث الدواء {medicine.Name}");
                TempData["Message"] = "تم تحديث الدواء بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
                return View("EditMedicine", medicine);
            }
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var medicine = _medicineRepository.GetById(id);

            if (medicine == null)
                return NotFound();

            _notificationService.Send("حذف دواء", $"تم حذف الدواء {medicine.Name}");
            _medicineRepository.DeleteById(medicine);
            _medicineRepository.Save();
            DeleteMedicineImage(medicine.Image);

            TempData["Message"] = "Medicine deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateMedicineLookups(int? selectedCategoryId = null, int? selectedManufacturerId = null)
        {
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", selectedCategoryId);
            ViewBag.Manufacturers = new SelectList(_context.Manufacturers.ToList(), "Id", "Name", selectedManufacturerId);
        }

        private static string BuildRxNavDescription(StockUpdateViewModel model)
        {
            var description = string.IsNullOrWhiteSpace(model.Description)
                ? "مستورد من RxNav."
                : model.Description.Trim();

            if (!string.IsNullOrWhiteSpace(model.RxCui))
                description = $"{description} RxCUI: {model.RxCui.Trim()}";

            return description;
        }

        private async Task<string> SaveMedicineImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return string.Empty;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException("Only image files are allowed.");

            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return fileName;
        }

        private void DeleteMedicineImage(string? imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return;

            var imagePath = Path.Combine(_environment.WebRootPath, "uploads", imageName);

            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);
        }
    }
}

