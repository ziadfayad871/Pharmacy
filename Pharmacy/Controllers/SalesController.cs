using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class SalesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
