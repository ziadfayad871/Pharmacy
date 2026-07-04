using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ManufacturersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
