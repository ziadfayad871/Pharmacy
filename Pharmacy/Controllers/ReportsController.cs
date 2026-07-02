using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
