using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
