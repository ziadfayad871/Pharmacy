using Microsoft.AspNetCore.Mvc;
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
        public MedicinesController(
    IMedicineRepository medicineRepository,
    MedicineService medicineService)
        {
            _medicineRepository = medicineRepository;
            _medicineService = medicineService;
        }
        public IActionResult Index()
        {
            var medicines = _medicineRepository.GetAll();
            return View("Medicines", medicines);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View("CreateMedicine");
        }[HttpPost]

        // Add  Medicine-related actions here, such as adding, updating, or deleting medicines
        
        public IActionResult Create(Medicines medicine)
        {
            if (!ModelState.IsValid)
                return View(medicine);

           _medicineService.AddMedicine(medicine);
            TempData["Message"] = "Medicine added successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        // Action to display the edit form for a medicine
        public IActionResult Edit(int id)
        {
            var medicine = _medicineRepository.GetById(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View("EditMedicine", medicine);
        }
        [HttpPost]
        // Action to handle the submission of the edit form
        public IActionResult Edit(Medicines medicine)
        {
            if (!ModelState.IsValid)
                return View(medicine);
            _medicineRepository.Update(medicine);
            _medicineRepository.Save();
            TempData["Message"] = "Medicine updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        // Action to display the delete confirmation for a medicine
        public IActionResult Delete(int id) {
            var medicine = _medicineRepository.GetById(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View("DeleteMedicine", medicine);
        }

        // Action to handle the deletion of a medicine
     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Medicines medicines)
        {
            var medicine = _medicineRepository.GetById(medicines.Id);

            if (medicine == null)
            {
                return NotFound();
            }

            _medicineRepository.DeleteById(medicine);
            _medicineRepository.Save();

            TempData["Message"] = "Medicine deleted successfully.";

            return RedirectToAction(nameof(Index));
        }


    }
}
