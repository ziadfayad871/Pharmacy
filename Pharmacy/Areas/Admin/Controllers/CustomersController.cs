using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomersController(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public IActionResult Index(string search)
        {
            var customers = string.IsNullOrWhiteSpace(search)
                ? _customerRepo.GetAll()
                : _customerRepo.GetCustomersByName(search);
            ViewData["Search"] = search;
            return View(customers);
        }
    }
}
