using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Repositories;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SalesController : Controller
    {
        private readonly IRepository<Sales> _salesrepo;
        private readonly IRepository<SaleDetails> _saledetailsrepo;
        private readonly SalesService _SalesServices;
        private readonly MedicineRepository _medicineService;
        public SalesController(IRepository<Sales> salesrepo, IRepository<SaleDetails> saledetailsrepo, SalesService SalesServices , MedicineRepository medicineService)
        {
            _salesrepo = salesrepo;
            _saledetailsrepo = saledetailsrepo;
            _SalesServices = SalesServices;
            _medicineService = medicineService;
        }

        public IActionResult Index()
        {
            var sale = _salesrepo.GetAll();
            return View();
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
        // Create 
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Sales sale )
        {
           
            if (ModelState.IsValid)
            {
                return View(sale);
            }
            foreach (var item in sale.SaleDetails)
            {
                var medo = _medicineService.GetById(item.SaleId); 
                medo.StockQuantity -= item.Quantity;
                _medicineService.Update(medo);
            }
            _medicineService.Save();
            _salesrepo.Add(sale);
            _salesrepo.Save();
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var sale = _salesrepo.GetById(id);
            if (sale == null)
            {
                return NotFound();
            }
            return View(sale);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Sales sale)
        {
            if (id != sale.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(sale);
            }
            _salesrepo.Update(sale);
            _salesrepo.Save();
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

            _salesrepo.DeleteById(sale);
            _salesrepo.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}