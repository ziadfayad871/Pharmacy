using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharmacy.Data;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;
using Pharmacy.Services;

namespace Pharmacy.Controllers
{
    public class MedicinesController : Controller
    {
        private readonly IMedicineRepository _medicineRepository;
        private readonly MedicineService _medicineService;
        private readonly PharmacyDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MedicinesController(
            IMedicineRepository medicineRepository,
            MedicineService medicineService,
            PharmacyDbContext context,
            IWebHostEnvironment environment)
        {
            _medicineRepository = medicineRepository;
            _medicineService = medicineService;
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var medicines = _medicineRepository.GetAll();
            return View("Medicines", medicines);
        }

        [HttpGet]
        public IActionResult Create()
        {
            PopulateMedicineLookups();
            return View("CreateMedicine");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicines medicine, IFormFile? imageFile)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
                    return View("CreateMedicine", medicine);
                }

                medicine.Image = await SaveMedicineImageAsync(imageFile);
                _medicineService.AddMedicine(medicine);

                TempData["Message"] = "Medicine added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
                return View("CreateMedicine", medicine);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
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
            if (!ModelState.IsValid)
            {
                PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
                return View("EditMedicine", medicine);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var oldImage = medicine.Image;
                    medicine.Image = await SaveMedicineImageAsync(imageFile);
                    DeleteMedicineImage(oldImage);
                }

                _medicineService.UpdateMedicine(medicine);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                PopulateMedicineLookups(medicine.CategoryId, medicine.ManufacturerId);
                return View("EditMedicine", medicine);
            }

            TempData["Message"] = "Medicine updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var medicine = _medicineRepository.GetById(id);

            if (medicine == null)
                return NotFound();

            return View("DeleteMedicine", medicine);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var medicine = _medicineRepository.GetById(id);

            if (medicine == null)
                return NotFound();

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
