using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class SuppliersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
