using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class ManufacturersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
