using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.DTOs;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ShopController : Controller
    {
        private const string CartSessionKey = "CustomerCart";
        private const string PendingCheckoutKey = "PendingStripeCheckout";
        private const string ProcessedSessionsKey = "ProcessedStripeSessions";

        private readonly PharmacyDbContext _context;
        private readonly SalesService _salesService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<Customers> _customerRepo;
        private readonly IConfiguration _configuration;
        private readonly StripePaymentService _stripe;

        public ShopController(
            PharmacyDbContext context,
            SalesService salesService,
            INotificationService notificationService,
            IRepository<Customers> customerRepo,
            IConfiguration configuration,
            StripePaymentService stripe)
        {
            _context = context;
            _salesService = salesService;
            _notificationService = notificationService;
            _customerRepo = customerRepo;
            _configuration = configuration;
            _stripe = stripe;
        }

        public async Task<IActionResult> Medicines(string? search, int? categoryId)
        {
            var query = _context.Medicines
                .Include(m => m.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Name.Contains(search) || m.scientificName.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(m => m.CategoryId == categoryId.Value);

            var medicines = await query.OrderBy(m => m.Name).ToListAsync();
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.CartCount = GetCart().Sum(c => c.Quantity);
            return View(medicines);
        }

        public async Task<IActionResult> Details(int id)
        {
            var medicine = await _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.Manufacturer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            ViewBag.CartCount = GetCart().Sum(c => c.Quantity);
            return View(medicine);
        }

        public IActionResult Cart()
        {
            var items = LoadCart();
            ViewBag.CartCount = items.Sum(i => i.Item.Quantity);
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id);
            if (medicine == null)
                return NotFound();

            if (quantity > medicine.StockQuantity)
                quantity = medicine.StockQuantity;

            if (quantity < 1)
            {
                TempData["CartError"] = "هذا الدواء غير متوفر في المخزون حالياً.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.MedicineId == id);
            if (existing != null)
                existing.Quantity = Math.Min(existing.Quantity + quantity, medicine.StockQuantity);
            else
                cart.Add(new CartItem { MedicineId = id, Quantity = quantity });

            SaveCart(cart);

            TempData["CartMessage"] = $"تمت إضافة «{medicine.Name}» إلى السلة.";
            return RedirectToAction(nameof(Cart));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCart(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MedicineId == id);
            if (item != null)
            {
                var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id);
                var max = medicine?.StockQuantity ?? 0;
                item.Quantity = quantity < 1 ? 1 : Math.Min(quantity, Math.Max(max, 1));
            }
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.MedicineId == id);
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        public IActionResult Checkout()
        {
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Customer"))
                return RedirectToAction("Login", "Account",
                    new { area = "Customer", returnUrl = Url.Action(nameof(Checkout)) });

            var items = LoadCart();
            if (items.Count == 0)
            {
                TempData["CartError"] = "سلتك فارغة. أضف بعض الأدوية قبل إتمام الطلب.";
                return RedirectToAction(nameof(Cart));
            }

            var customerId = GetCustomerId();
            var customer = _customerRepo.GetById(customerId);

            ViewBag.Customer = customer;
            ViewBag.CartCount = items.Sum(i => i.Item.Quantity);
            ViewBag.TabbyPublicKey = _configuration["Tabby:PublicKey"];
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(string? address, string? notes, string? paymentMethod)
        {
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Customer"))
                return RedirectToAction("Login", "Account",
                    new { area = "Customer", returnUrl = Url.Action(nameof(Checkout)) });

            var items = LoadCart();
            if (items.Count == 0)
            {
                TempData["CartError"] = "سلتك فارغة. أضف بعض الأدوية قبل إتمام الطلب.";
                return RedirectToAction(nameof(Cart));
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                ModelState.AddModelError("Address", "عنوان التوصيل مطلوب لإتمام الطلب.");
                var customer = _customerRepo.GetById(GetCustomerId());
                ViewBag.Customer = customer;
                ViewBag.CartCount = items.Sum(i => i.Item.Quantity);
                ViewBag.TabbyPublicKey = _configuration["Tabby:PublicKey"];
                return View(items);
            }

            var customerId = GetCustomerId();

            var selectedPayment = PaymentMethods.All.Contains(paymentMethod)
                ? paymentMethod
                : PaymentMethods.Cash;

            // الدفع الإلكتروني: توجيه لصفحة Stripe وتأكيد الطلب بعد نجاح الدفع
            if (selectedPayment != PaymentMethods.Cash && _stripe.IsEnabled)
            {
                try
                {
                    var lineItems = items.Select(i => (
                        Name: i.Medicine.Name,
                        Amount: i.Medicine.Price,
                        Quantity: i.Item.Quantity)).ToList();

                    var successUrl = $"{Request.Scheme}://{Request.Host}" +
                        Url.Action(nameof(PaymentSuccess), "Shop", new { area = "Customer" });

                    var cancelUrl = $"{Request.Scheme}://{Request.Host}" +
                        Url.Action(nameof(PaymentCancel), "Shop", new { area = "Customer" });

                    var customer = _customerRepo.GetById(customerId);

                    HttpContext.Session.SetString(PendingCheckoutKey, JsonSerializer.Serialize(new
                    {
                        Address = address.Trim(),
                        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                        PaymentMethod = selectedPayment
                    }));

                    var session = _stripe.CreateCheckoutSession(
                        lineItems,
                        successUrl,
                        cancelUrl,
                        customer?.Email,
                        new Dictionary<string, string>
                        {
                            ["CustomerId"] = customerId.ToString(),
                            ["Area"] = "Customer"
                        });

                    return Redirect(session.Url);
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "تعذر الاتصال بخدمة الدفع الإلكتروني حالياً. حاول مجدداً أو اختر الدفع عند الاستلام.");
                    var customer = _customerRepo.GetById(customerId);
                    ViewBag.Customer = customer;
                    ViewBag.CartCount = items.Sum(i => i.Item.Quantity);
                    ViewBag.TabbyPublicKey = _configuration["Tabby:PublicKey"];
                    return View(items);
                }
            }

            // الدفع عند الاستلام: تأكيد الطلب فوراً
            try
            {
                var sale = CompleteSale(customerId, address, notes, PaymentMethods.Cash);
                return RedirectToAction(nameof(OrderConfirmed));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var customer = _customerRepo.GetById(customerId);
                ViewBag.Customer = customer;
                ViewBag.CartCount = items.Sum(i => i.Item.Quantity);
                ViewBag.TabbyPublicKey = _configuration["Tabby:PublicKey"];
                return View(items);
            }
        }

        [HttpGet]
        public IActionResult PaymentSuccess(string? sessionId)
        {
            if (!IsCustomer())
                return RedirectToAction("Login", "Account",
                    new { area = "Customer", returnUrl = Url.Action(nameof(PaymentSuccess)) });

            if (string.IsNullOrWhiteSpace(sessionId))
                return RedirectToAction(nameof(Checkout));

            // منع معالجة نفس الجلسة مرتين
            var processed = HttpContext.Session.GetString(ProcessedSessionsKey);
            var processedList = string.IsNullOrEmpty(processed)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(processed) ?? new List<string>();

            if (processedList.Contains(sessionId))
                return RedirectToAction(nameof(OrderConfirmed));

            Stripe.Checkout.Session? stripeSession;
            try
            {
                stripeSession = _stripe.GetSession(sessionId);
            }
            catch
            {
                TempData["CartError"] = "تعذر التحقق من حالة الدفع. تواصل معنا لو تم خصم المبلغ.";
                return RedirectToAction(nameof(Checkout));
            }

            if (!_stripe.IsPaymentPaid(stripeSession))
            {
                TempData["CartError"] = "لم يتم تأكيد الدفع. لو تم خصم المبلغ منك فسيعود خلال أيام قليلة.";
                return RedirectToAction(nameof(Checkout));
            }

            var pendingJson = HttpContext.Session.GetString(PendingCheckoutKey);
            if (string.IsNullOrEmpty(pendingJson))
            {
                TempData["CartError"] = "بيانات الطلب غير متوفرة. أعد إتمام الطلب من جديد.";
                return RedirectToAction(nameof(Checkout));
            }

            var items = LoadCart();
            if (items.Count == 0)
            {
                processedList.Add(sessionId);
                HttpContext.Session.SetString(ProcessedSessionsKey, JsonSerializer.Serialize(processedList));
                return RedirectToAction(nameof(OrderConfirmed));
            }

            var pending = JsonSerializer.Deserialize<PendingCheckoutData>(pendingJson);
            var customerId = GetCustomerId();

            try
            {
                var sale = CompleteSale(
                    customerId,
                    pending?.Address ?? string.Empty,
                    pending?.Notes,
                    pending?.PaymentMethod ?? PaymentMethods.Card);

                processedList.Add(sessionId);
                HttpContext.Session.SetString(ProcessedSessionsKey, JsonSerializer.Serialize(processedList));
                HttpContext.Session.Remove(PendingCheckoutKey);

                return RedirectToAction(nameof(OrderConfirmed));
            }
            catch (Exception ex)
            {
                TempData["CartError"] = ex.Message;
                return RedirectToAction(nameof(Checkout));
            }
        }

        [HttpGet]
        public IActionResult PaymentCancel()
        {
            TempData["CartError"] = "تم إلغاء الدفع. طلبك لم يتأكد — جرب مرة أخرى.";
            return RedirectToAction(nameof(Checkout));
        }

        public IActionResult OrderConfirmed()
        {
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Customer"))
                return RedirectToAction("Login", "Account",
                    new { area = "Customer", returnUrl = Url.Action(nameof(OrderConfirmed)) });

            ViewBag.CartCount = GetCart().Sum(c => c.Quantity);
            return View();
        }

        // ================= Cart helpers =================

        private Sales CompleteSale(int customerId, string address, string? notes, string paymentMethod)
        {
            var items = LoadCart();

            var saleDetails = new List<SaleDetails>();
            foreach (var item in items)
            {
                var medicine = _context.Medicines.FirstOrDefault(m => m.Id == item.Item.MedicineId);
                if (medicine == null)
                    throw new Exception($"الدواء رقم {item.Item.MedicineId} غير موجود.");
                saleDetails.Add(new SaleDetails
                {
                    MedicineId = medicine.Id,
                    Quantity = item.Item.Quantity,
                    UnitPrice = medicine.Price
                });
            }

            var sale = new Sales
            {
                CustomerId = customerId,
                UserId = customerId,
                Date = DateTime.Now,
                Discount = 0,
                TotalAmount = 0,
                Status = SaleStatuses.Pending,
                PaymentMethod = paymentMethod,
                ShippingAddress = address.Trim(),
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            _salesService.ProcessSale(sale, saleDetails);

            SaveCart(new List<CartItem>());

            var pointsEarned = (int)Math.Floor(sale.TotalAmount / 10);
            if (pointsEarned > 0)
            {
                var customer = _customerRepo.GetById(customerId);
                if (customer != null)
                {
                    customer.Points += pointsEarned;
                    _customerRepo.Update(customer);
                    _customerRepo.Save();
                }
            }

            _notificationService.Send(
                "طلب جديد من العملاء",
                $"تم إرسال طلب جديد بقيمة {sale.TotalAmount.ToString("0.00")} ج.م — الدفع: {paymentMethod}");

            TempData["OrderId"] = sale.Id;
            TempData["OrderTotal"] = sale.TotalAmount.ToString("0.00");
            TempData["OrderAddress"] = sale.ShippingAddress;
            TempData["OrderNotes"] = sale.Notes;
            TempData["OrderPoints"] = pointsEarned.ToString();

            return sale;
        }

        private bool IsCustomer()
        {
            return User.Identity?.IsAuthenticated == true && User.IsInRole("Customer");
        }

        private sealed class PendingCheckoutData
        {
            public string? Address { get; set; }
            public string? Notes { get; set; }
            public string? PaymentMethod { get; set; }
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();
            try
            {
                return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
            }
            catch
            {
                return new List<CartItem>();
            }
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
        }

        private List<(CartItem Item, Medicines Medicine, decimal Subtotal)> LoadCart()
        {
            var cart = GetCart();
            var result = new List<(CartItem, Medicines, decimal)>();
            foreach (var item in cart)
            {
                var medicine = _context.Medicines.FirstOrDefault(m => m.Id == item.MedicineId);
                if (medicine == null)
                    continue;
                result.Add((item, medicine, medicine.Price * item.Quantity));
            }
            return result;
        }

        private int GetCustomerId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var id) ? id : 0;
        }
    }
}
