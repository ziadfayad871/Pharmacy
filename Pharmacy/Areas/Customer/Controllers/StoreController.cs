using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class StoreController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction(nameof(ShopController.Medicines), "Shop", new { area = "Customer" });
        }
    }
}
