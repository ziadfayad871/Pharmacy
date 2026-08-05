using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Repositories;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SalesController : Controller
    {
        private readonly IRepository<Sales> _salesrepo;
        private readonly IRepository<SaleDetails> _saledetailsrepo;
        private readonly SalesService _SalesServices;
        private readonly MedicineRepository _medicineService;
        private readonly IRepository<Customers> _customerrepo;
        private readonly IRepository<Medicines> _medrepo;
        private readonly INotificationService _notificationService;
        public SalesController(IRepository<Sales> salesrepo, IRepository<SaleDetails> saledetailsrepo, SalesService SalesServices, MedicineRepository medicineService, IRepository<Customers> customerrepo, IRepository<Medicines> medrepo, INotificationService notificationService)
        {
            _salesrepo = salesrepo;
            _saledetailsrepo = saledetailsrepo;
            _SalesServices = SalesServices;
            _medicineService = medicineService;
            _customerrepo = customerrepo;
            _medrepo = medrepo;
            _notificationService = notificationService;
        }

        public IActionResult Index()
        {
            var sales = _salesrepo.GetAll().OrderByDescending(s => s.Id);
            return View(sales);
        }
        // details 
        public IActionResult Details(int id)
        {
            var sale = _salesrepo.GetById(id);
            if (sale == null)
            {
                return NotFound();
            }
            var saleDetails = _saledetailsrepo.GetAll().Where(sd => sd.SaleId == id).ToList();
            ViewBag.SaleDetails = saleDetails;
            return View(sale);
        }

        // طباعة فاتورة احترافية
        public IActionResult PrintInvoice(int id)
        {
            var sale = _salesrepo.GetById(id);
            if (sale == null)
            {
                return NotFound();
            }

            var saleDetails = _saledetailsrepo.GetAll().Where(sd => sd.SaleId == id).ToList();
            ViewBag.SaleDetails = saleDetails;
            ViewBag.Customer = _customerrepo.GetById(sale.CustomerId);
            return View(sale);
        }
        [HttpGet]
        public IActionResult Create()
        {
            PopulateLookups();
            return View(new Sales { Date = DateTime.Now });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Sales sale)
        {
            if (!ModelState.IsValid)
            {
                PopulateLookups();
                return View(sale);
            }
            try
            {
                sale.Status = SaleStatuses.Completed;
                sale.PaymentMethod = PaymentMethods.All.Contains(sale.PaymentMethod) ? sale.PaymentMethod : PaymentMethods.Cash;

                _SalesServices.ProcessSale(sale, sale.SaleDetails);

                _notificationService.Send(
                    "فاتورة جديدة",
                    $"تم إضافة فاتورة مبيعات رقم {sale.Id}");

                TempData["Message"] = "تم إضافة الفاتورة بنجاح.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(sale);
            }
        }
            [HttpGet]
        public IActionResult Edit(int id)
        {
            var sale = _salesrepo.GetById(id);
            if (sale == null)
                return NotFound();

            PopulateLookups();
            return View(sale);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Sales sale)
        {
            if (id != sale.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                PopulateLookups();
                return View(sale);
            }
            try
            {
                var existing = _salesrepo.GetById(id);
                if (existing == null)
                    return NotFound();

                existing.CustomerId = sale.CustomerId;
                existing.Date = sale.Date;
                existing.Discount = sale.Discount;
                existing.Status = SaleStatuses.All.Contains(sale.Status) ? sale.Status : existing.Status;
                existing.PaymentMethod = PaymentMethods.All.Contains(sale.PaymentMethod) ? sale.PaymentMethod : existing.PaymentMethod;
                existing.ShippingAddress = string.IsNullOrWhiteSpace(sale.ShippingAddress) ? null : sale.ShippingAddress.Trim();
                existing.Notes = string.IsNullOrWhiteSpace(sale.Notes) ? null : sale.Notes.Trim();

                var details = _saledetailsrepo.GetAll().Where(sd => sd.SaleId == id).ToList();
                existing.TotalAmount = details.Sum(d => d.Quantity * d.UnitPrice) - existing.Discount;

                _salesrepo.Update(existing);
                _salesrepo.Save();
                _notificationService.Send("تحديث فاتورة", $"تم تحديث فاتورة المبيعات رقم {sale.Id}");
                TempData["Message"] = "تم تحديث الفاتورة بنجاح.";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                PopulateLookups();
                return View(sale);
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeStatus(int id, string status)
        {
            var sale = _salesrepo.GetById(id);
            if (sale == null)
                return NotFound();

            if (!SaleStatuses.All.Contains(status))
                return BadRequest();

            sale.Status = status;
            _salesrepo.Update(sale);
            _salesrepo.Save();
            _notificationService.Send("تحديث حالة طلب", $"تم تحديث حالة الفاتورة رقم {sale.Id} إلى {status}");
            TempData["Message"] = "تم تحديث حالة الفاتورة بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var sale = _salesrepo.GetById(id);
            if (sale == null)
                return NotFound();

            var details = _saledetailsrepo.GetAll().Where(sd => sd.SaleId == id).ToList();
            foreach (var item in details)
            {
                var medicine = _medrepo.GetById(item.MedicineId);
                if (medicine != null)
                {
                    medicine.StockQuantity += item.Quantity;
                    _medrepo.Update(medicine);
                }
            }

            _salesrepo.DeleteById(sale);
            _salesrepo.Save();
            _notificationService.Send("حذف فاتورة", $"تم حذف فاتورة المبيعات رقم {sale.Id}");
            TempData["Message"] = "تم حذف الفاتورة بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateLookups()
        {
            ViewBag.Customers = new SelectList(_customerrepo.GetAll(), "Id", "Name");
            ViewBag.Medicines = new SelectList(_medrepo.GetAll(), "Id", "Name");
        }
    }
}