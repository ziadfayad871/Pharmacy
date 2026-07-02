using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class PurchasesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
