using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class EmployeesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
