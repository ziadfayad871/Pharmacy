using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
