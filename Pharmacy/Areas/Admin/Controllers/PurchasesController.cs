using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PurchasesController : Controller
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly PurchaseService _purchaseService;
        private readonly IRepository<Suppliers> _supplierRepository;
        private readonly IRepository<Medicines> _medicineRepository;
        private readonly INotificationService _notificationService;

        public PurchasesController(
            IPurchaseRepository purchaseRepository,
            PurchaseService purchaseService,
            IRepository<Suppliers> supplierRepository,
            IRepository<Medicines> medicineRepository,
            INotificationService notificationService)
        {
            _purchaseRepository = purchaseRepository;
            _purchaseService = purchaseService;
            _supplierRepository = supplierRepository;
            _medicineRepository = medicineRepository;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var purchases = _purchaseRepository.GetAll().OrderByDescending(p => p.Id);
            return View(purchases);
        }

        [HttpGet]
        public IActionResult Create()
        {
            PopulateLookups();
            return View(new Purchases { Date = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Purchases purchase, List<PurchaseDetails> purchaseDetails)
        {
            try
            {
                _purchaseService.AddPurchase(purchase, purchaseDetails);
                _notificationService.Send("مشتريات جديدة", $"تم إضافة فاتورة مشتريات رقم {purchase.Id}");
                TempData["Message"] = "تم إضافة المشتريات بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                PopulateLookups();
                return View(purchase);
            }
        }

        public IActionResult GetPurchasesBySupplier(int supplierId)
        {
            var purchases = _purchaseRepository.GetPurchasesBySupplier(supplierId);
            return Json(purchases);
        }

        // طباعة فاتورة مشتريات احترافية
        public IActionResult PrintInvoice(int id)
        {
            var purchase = _purchaseRepository.GetByIdWithDetails(id);
            if (purchase == null)
                return NotFound();

            return View(purchase);
        }

        [HttpPost]
        public IActionResult GetTotalPurchases(int supplierId)
        {
            var totalPurchases = _purchaseRepository.GetTotalPurchases(supplierId);
            return Json(totalPurchases);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var purchase = _purchaseRepository.GetById(id);
            if (purchase == null)
                return NotFound();

            PopulateLookups();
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
                _notificationService.Send("تحديث مشتريات", $"تم تحديث فاتورة المشتريات رقم {purchase.Id}");
                TempData["Message"] = "تم تحديث المشتريات بنجاح.";
                return RedirectToAction(nameof(Index));
            }
            PopulateLookups();
            return View(purchase);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var purchase = _purchaseRepository.GetById(id);
            if (purchase == null)
                return NotFound();

            return View(purchase);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var purchase = _purchaseRepository.GetByIdWithDetails(id);
            if (purchase == null)
                return NotFound();

            foreach (var item in purchase.PurchaseDetails)
            {
                var medicine = _medicineRepository.GetById(item.MedicineId);
                if (medicine != null)
                {
                    medicine.StockQuantity -= item.Quantity;
                    _medicineRepository.Update(medicine);
                }
            }

            _purchaseRepository.DeleteById(purchase);
            _purchaseRepository.Save();
            _notificationService.Send("حذف مشتريات", $"تم حذف فاتورة المشتريات رقم {purchase.Id}");
            TempData["Message"] = "تم حذف المشتريات بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateLookups()
        {
            ViewBag.Suppliers = new SelectList(_supplierRepository.GetAll(), "Id", "Name");
            ViewBag.Medicines = new SelectList(_medicineRepository.GetAll(), "Id", "Name");
        }
    }
}
