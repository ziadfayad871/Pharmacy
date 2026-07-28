using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class PurchasesController : Controller
    {
        private readonly IPurchaseRepository _purchaseRepository;
private readonly PurchaseService _purchaseService;
        public PurchasesController(IPurchaseRepository purchaseRepository, PurchaseService purchaseService)
        {
            _purchaseRepository = purchaseRepository;
            _purchaseService = purchaseService;
        }
        public IActionResult Index()
        {
            var purchases = _purchaseRepository.GetAll();
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Purchases purchase, List<PurchaseDetails> purchaseDetails)
        {
            try
            {
                _purchaseService.AddPurchase(purchase, purchaseDetails);
                _purchaseRepository.Save();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(purchase);
            }
            
            
        }
        public IActionResult GetPurchasesBySupplier(int supplierId)
        {
            var purchases = _purchaseRepository.GetPurchasesBySupplier(supplierId);
            return Json(purchases);
        }
        [HttpGet]
        public IActionResult GetTotalPurchases() { return View(); }
        [HttpPost]
        public IActionResult GetTotalPurchases(int supplierId)
        {
            var totalPurchases = _purchaseRepository.GetTotalPurchases();
            return Json(totalPurchases);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var purchase = _purchaseRepository.GetById(id);
            if (purchase == null)
            {
                return NotFound();
            }
            return View(purchase);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Purchases purchase)
        {
            if (ModelState.IsValid)
            {
                _purchaseRepository.Update(purchase);
                _purchaseRepository.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(purchase);
        }
        [HttpGet]
        public IActionResult Delete(int id) {
            var purchase = _purchaseRepository.GetById(id);
            if (purchase == null)
            {
                return NotFound();
            }
            return View(purchase);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var purchase = _purchaseRepository.GetById(id);
            if (purchase == null)
            {
                return NotFound();
            }
            _purchaseRepository.DeleteById(purchase);
            _purchaseRepository.Save();
            return RedirectToAction(nameof(Index));
        }

    }
}
