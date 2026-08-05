using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class InventoryController : Controller
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryController(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public IActionResult Index()
        {
            var logs = _inventoryRepository.GetAllWithMedicine().OrderByDescending(l => l.Id);
            return View(logs);
        }

        public IActionResult Details(int id)
        {
            var log = _inventoryRepository.GetByIdWithMedicine(id);

            if (log == null)
                return NotFound();

            return View(log);
        }
    }
}