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

        private static string FlowLogPath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Pharmacy", "stripe-flow.log");

        private static void FlowLog(string message)
        {
            try
            {
                var dir = Path.GetDirectoryName(FlowLogPath);
                if (dir != null)
                    Directory.CreateDirectory(dir);
                System.IO.File.AppendAllText(
                    FlowLogPath,
                    $"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}");
            }
            catch
            {
                // logging is best-effort
            }
        }

        private readonly PharmacyDbContext _context;
        private readonly CheckoutOrderService _checkoutOrderService;
        private readonly INotificationService _notificationService;
        private readonly IRepository<Customers> _customerRepo;
        private readonly IConfiguration _configuration;
        private readonly StripePaymentService _stripe;

        public ShopController(
            PharmacyDbContext context,
            CheckoutOrderService checkoutOrderService,
            INotificationService notificationService,
            IRepository<Customers> customerRepo,
            IConfiguration configuration,
            StripePaymentService stripe)
        {
            _context = context;
            _checkoutOrderService = checkoutOrderService;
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
        public IActionResult GetCartSummary()
        {
            var cart = GetCart();
            var ids = cart.Select(c => c.MedicineId).ToList();
            var prices = _context.Medicines
                .Where(m => ids.Contains(m.Id))
                .ToDictionary(m => m.Id, m => m.Price);
            var total = cart.Sum(c => c.Quantity * prices.GetValueOrDefault(c.MedicineId, 0));
            return Json(new { success = true, total = total.ToString("0.00"), cartCount = cart.Sum(c => c.Quantity) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCart(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MedicineId == id);
            if (item == null)
                return Json(new { success = false, message = "المنتج غير موجود في السلة." });

            var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id);
            var max = medicine?.StockQuantity ?? 0;
            if (max <= 0)
                return Json(new { success = false, message = "هذا المنتج غير متوفر حالياً." });

            item.Quantity = quantity < 1 ? 1 : Math.Min(quantity, max);
            SaveCart(cart);

            var ids = cart.Select(c => c.MedicineId).ToList();
            var prices = _context.Medicines
                .Where(m => ids.Contains(m.Id))
                .ToDictionary(m => m.Id, m => m.Price);

            var total = cart.Sum(c => c.Quantity * prices.GetValueOrDefault(c.MedicineId, 0));
            var cartCount = cart.Sum(c => c.Quantity);

            return Json(new
            {
                success = true,
                quantity = item.Quantity,
                subtotal = (item.Quantity * prices.GetValueOrDefault(id, 0)).ToString("0.00"),
                total = total.ToString("0.00"),
                cartCount
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.MedicineId == id);
            SaveCart(cart);
            return Json(new { success = true });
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

                    _context.PendingPayments.Add(new Pharmacy.Domain.Entities.PendingPayments
                    {
                        StripeSessionId = session.Id,
                        CustomerId = customerId,
                        Address = address.Trim(),
                        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                        PaymentMethod = selectedPayment,
                        CartJson = JsonSerializer.Serialize(items.Select(i => new CartItem
                        {
                            MedicineId = i.Item.MedicineId,
                            Quantity = i.Item.Quantity
                        })),
                        AmountTotal = items.Sum(i => i.Subtotal)
                    });
                    _context.SaveChanges();

                    FlowLog($"CheckoutCARD: cust={customerId} method={selectedPayment} sid={session.Id} amount={items.Sum(i => i.Subtotal)} successUrl={successUrl}");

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
                var sale = CompleteSale(customerId, address, notes, PaymentMethods.Cash,
                    items.Select(i => i.Item).ToList());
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
            {
                FlowLog($"PaymentSuccess: NOT AUTH customer={User.Identity?.Name} -> Login");
                return RedirectToAction("Login", "Account",
                    new { area = "Customer", returnUrl = Url.Action(nameof(PaymentSuccess)) });
            }

            if (string.IsNullOrWhiteSpace(sessionId))
            {
                var fallbackResult = RecoverByCustomer();
                if (fallbackResult != null)
                    return fallbackResult;

                FlowLog("PaymentSuccess: NO sessionId -> Checkout");
                return RedirectToAction(nameof(Checkout));
            }

            FlowLog($"PaymentSuccess: ENTER customer={User.Identity?.Name} sid={sessionId} IsAuth={User.Identity?.IsAuthenticated}");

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
                FlowLog($"PaymentSuccess: GetSession OK payStatus={stripeSession?.PaymentStatus} status={stripeSession?.Status}");
            }
            catch (Exception ex)
            {
                FlowLog($"PaymentSuccess: GetSession THREW {ex.GetType().Name} {ex.Message}");
                TempData["CartError"] = "تعذر التحقق من حالة الدفع. تواصل معنا لو تم خصم المبلغ.";
                return RedirectToAction(nameof(Checkout));
            }

            if (!_stripe.IsPaymentPaid(stripeSession))
            {
                FlowLog($"PaymentSuccess: NOT PAID payStatus={stripeSession?.PaymentStatus} status={stripeSession?.Status} -> Checkout");
                TempData["CartError"] = "لم يتم تأكيد الدفع. لو تم خصم المبلغ منك فسيعود خلال أيام قليلة.";
                return RedirectToAction(nameof(Checkout));
            }

            var pending = _context.PendingPayments
                .FirstOrDefault(p => p.StripeSessionId == sessionId);

            if (pending != null)
            {
                FlowLog($"PaymentSuccess: PENDING FOUND id={pending.Id} status={pending.Status} cust={pending.CustomerId}");

                if (pending.Status == "Completed")
                {
                    var completedSale = _context.Sales
                        .Where(s => s.CustomerId == pending.CustomerId && s.PaymentMethod == pending.PaymentMethod)
                        .OrderByDescending(s => s.Id)
                        .FirstOrDefault();
                    if (completedSale != null)
                    {
                        TempData["OrderId"] = completedSale.Id.ToString();
                        TempData["OrderTotal"] = completedSale.TotalAmount.ToString("0.00");
                        TempData["OrderAddress"] = completedSale.ShippingAddress;
                        TempData["OrderNotes"] = completedSale.Notes;
                        TempData["OrderPoints"] = ((int)Math.Floor(completedSale.TotalAmount / 10)).ToString();
                    }

                    processedList.Add(sessionId);
                    HttpContext.Session.SetString(ProcessedSessionsKey, JsonSerializer.Serialize(processedList));
                    FlowLog("PaymentSuccess: PENDING COMPLETED -> OrderConfirmed");
                    return RedirectToAction(nameof(OrderConfirmed));
                }

                var completedResult = ProcessPendingPayment(pending);
                processedList.Add(sessionId);
                HttpContext.Session.SetString(ProcessedSessionsKey, JsonSerializer.Serialize(processedList));

                FlowLog($"PaymentSuccess: PROCESS pending result={completedResult}");
                return completedResult
                    ? RedirectToAction(nameof(OrderConfirmed))
                    : RedirectToAction(nameof(Checkout));
            }
            else
            {
                FlowLog($"PaymentSuccess: NO PENDING ROW for {sessionId} -> fallback session flow");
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

            var pendingSession = JsonSerializer.Deserialize<PendingCheckoutData>(pendingJson);
            var customerId = GetCustomerId();

            try
            {
                CompleteSale(
                    customerId,
                    pendingSession?.Address ?? string.Empty,
                    pendingSession?.Notes,
                    pendingSession?.PaymentMethod ?? PaymentMethods.Card,
                    items.Select(i => i.Item).ToList());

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

        private IActionResult? RecoverByCustomer()
        {
            var customerId = GetCustomerId();
            if (customerId <= 0)
                return null;

            var recentSids = _context.PendingPayments
                .Where(p => p.CustomerId == customerId)
                .OrderByDescending(p => p.Id)
                .Select(p => p.StripeSessionId)
                .Take(10)
                .ToList();

            FlowLog($"PaymentSuccess: fallback scanning {recentSids.Count} pending rows for cust={customerId}");

            foreach (var pSid in recentSids)
            {
                Stripe.Checkout.Session? fbSession;
                try
                {
                    fbSession = _stripe.GetSession(pSid);
                }
                catch (Exception ex)
                {
                    FlowLog($"PaymentSuccess: fallback GetSession THREW {ex.GetType().Name} {ex.Message}");
                    continue;
                }

                if (fbSession == null || !_stripe.IsPaymentPaid(fbSession))
                {
                    FlowLog($"PaymentSuccess: fallback NOT PAID sid={pSid} payStatus={fbSession?.PaymentStatus} status={fbSession?.Status}");
                    continue;
                }

                var fbPend = _context.PendingPayments
                    .FirstOrDefault(p => p.StripeSessionId == pSid);
                FlowLog($"PaymentSuccess: fallback PAID pend={(fbPend?.Id).ToString() ?? "?"} sid={pSid}");

                if (fbPend == null)
                    continue;

                if (fbPend.Status == "Completed")
                {
                    var completedSale = _context.Sales
                        .Where(s => s.CustomerId == fbPend.CustomerId && s.PaymentMethod == fbPend.PaymentMethod)
                        .OrderByDescending(s => s.Id)
                        .FirstOrDefault();
                    if (completedSale != null)
                    {
                        TempData["OrderId"] = completedSale.Id.ToString();
                        TempData["OrderTotal"] = completedSale.TotalAmount.ToString("0.00");
                        TempData["OrderAddress"] = completedSale.ShippingAddress;
                        TempData["OrderNotes"] = completedSale.Notes;
                        TempData["OrderPoints"] = ((int)Math.Floor(completedSale.TotalAmount / 10)).ToString();
                    }

                    FlowLog("PaymentSuccess: fallback PENDING COMPLETED -> OrderConfirmed");
                    return RedirectToAction(nameof(OrderConfirmed));
                }

                var ok = ProcessPendingPayment(fbPend);
                FlowLog($"PaymentSuccess: fallback PROCESS pending={fbPend.Id} result={ok}");
                return ok
                    ? RedirectToAction(nameof(OrderConfirmed))
                    : RedirectToAction(nameof(Checkout));
            }

            return null;
        }

        private bool ProcessPendingPayment(Pharmacy.Domain.Entities.PendingPayments pending)
        {
            if (pending.Status != "Pending")
                return pending.Status == "Completed";

            pending.Status = "Processing";
            _context.SaveChanges();

            try
            {
                var cartItems = JsonSerializer.Deserialize<List<CartItem>>(pending.CartJson) ?? new List<CartItem>();
                if (cartItems.Count == 0)
                    throw new Exception("بيانات الطلب غير متوفرة.");

                CompleteSale(
                    pending.CustomerId,
                    pending.Address,
                    pending.Notes,
                    pending.PaymentMethod,
                    cartItems);

                pending.Status = "Completed";
                pending.ProcessedAt = DateTime.Now;
                _context.SaveChanges();
                FlowLog($"ProcessPendingPayment: OK pending={pending.Id} sale created");
                return true;
            }
            catch (Exception ex)
            {
                pending.Status = "Failed";
                _context.SaveChanges();
                FlowLog($"ProcessPendingPayment: FAILED pending={pending.Id} {ex.GetType().Name} {ex.Message}");
                return false;
            }
        }

        [HttpGet]
        public IActionResult PaymentCancel()
        {
            FlowLog($"PaymentCancel: customer={User.Identity?.Name} -> Checkout");
            TempData["CartError"] = "�� ����� �����. ���� �� ����� � ��� ��� ����.";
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

        private Sales CompleteSale(int customerId, string address, string? notes, string paymentMethod, List<CartItem> cartItems)
        {
            var sale = _checkoutOrderService.CreateSale(customerId, address, notes, paymentMethod, cartItems);

            SaveCart(new List<CartItem>());

            TempData["OrderId"] = sale.Id;
            TempData["OrderTotal"] = sale.TotalAmount.ToString("0.00");
            TempData["OrderAddress"] = sale.ShippingAddress;
            TempData["OrderNotes"] = sale.Notes;
            TempData["OrderPoints"] = ((int)Math.Floor(sale.TotalAmount / 10)).ToString();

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
