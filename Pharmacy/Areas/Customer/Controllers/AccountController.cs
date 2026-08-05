using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AccountController : Controller
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly PharmacyDbContext _context;
        private readonly IEmailService _emailService;

        public AccountController(ICustomerRepository customerRepo, IHttpClientFactory httpClientFactory, IConfiguration configuration, PharmacyDbContext context, IEmailService emailService)
        {
            _customerRepo = customerRepo;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });
            ViewBag.GoogleClientId = _configuration["Google:ClientId"];
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Customers model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.PasswordHash) ||
                string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(string.Empty, "جميع الحقول مطلوبة.");
                return View(model);
            }

            if (model.PasswordHash!.Length < 6)
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور يجب أن تكون 6 أحرف على الأقل.");
                return View(model);
            }

            if (_customerRepo.EmailExists(model.Email!))
            {
                ModelState.AddModelError(string.Empty, "هذا البريد الإلكتروني مسجل بالفعل.");
                return View(model);
            }

            var customer = new Customers
            {
                Name = model.Name.Trim(),
                Phone = model.Phone?.Trim() ?? string.Empty,
                Email = model.Email!.Trim(),
                PasswordHash = HashPassword(model.PasswordHash!),
                Points = 0
            };

            _customerRepo.Add(customer);
            _customerRepo.Save();

            return RedirectToAction(nameof(Login), new { registered = true });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(bool? registered = false, bool? reseted = false, string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });

            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Registered"] = registered;
            ViewData["Reseted"] = reseted;
            ViewBag.GoogleClientId = _configuration["Google:ClientId"];
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني وكلمة المرور مطلوبان.");
                return View();
            }

            var customer = _customerRepo.GetByEmail(email.Trim());
            if (customer == null || !VerifyPassword(password, customer.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, customer.Name),
                new(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new(ClaimTypes.Email, customer.Email!),
                new(ClaimTypes.Role, "Customer")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = rememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 30 : 1)
                });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        [AllowAnonymous]
        public IActionResult Orders()
        {
            if (!IsCustomer())
                return RedirectToCustomerLogin();
            var orders = _customerRepo.GetOrders(GetCustomerId());
            return View(orders);
        }

        [AllowAnonymous]
        public IActionResult OrderDetails(int id)
        {
            if (!IsCustomer())
                return RedirectToCustomerLogin();

            var customerId = GetCustomerId();
            var order = _customerRepo.GetOrderById(id);
            if (order == null || order.CustomerId != customerId)
                return NotFound();

            return View(order);
        }

        [AllowAnonymous]
        public IActionResult Profile()
        {
            if (!IsCustomer())
                return RedirectToCustomerLogin();

            var customer = _customerRepo.GetById(GetCustomerId());
            if (customer == null)
                return RedirectToCustomerLogin();

            return View(customer);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(string name, string phone)
        {
            if (!IsCustomer())
                return RedirectToCustomerLogin();

            var customer = _customerRepo.GetById(GetCustomerId());
            if (customer == null)
                return RedirectToCustomerLogin();

            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("Name", "الاسم مطلوب.");
                return View(customer);
            }

            customer.Name = name.Trim();
            customer.Phone = string.IsNullOrWhiteSpace(phone) ? string.Empty : phone.Trim();
            _customerRepo.Update(customer);
            _customerRepo.Save();

            TempData["ProfileMessage"] = "تم تحديث بياناتك بنجاح.";
            return RedirectToAction(nameof(Profile));
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(string currentPassword, string newPassword)
        {
            if (!IsCustomer())
                return RedirectToCustomerLogin();

            var customer = _customerRepo.GetById(GetCustomerId());
            if (customer == null)
                return RedirectToCustomerLogin();

            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور الحالية والجديدة مطلوبتان.");
                return View(nameof(Profile), customer);
            }

            if (newPassword.Length < 6)
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور الجديدة يجب أن تكون 6 أحرف على الأقل.");
                return View(nameof(Profile), customer);
            }

            if (!VerifyPassword(currentPassword, customer.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور الحالية غير صحيحة.");
                return View(nameof(Profile), customer);
            }

            customer.PasswordHash = HashPassword(newPassword);
            _customerRepo.Update(customer);
            _customerRepo.Save();

            TempData["ProfileMessage"] = "تم تغيير كلمة المرور بنجاح.";
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });

            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني مطلوب.");
                return View();
            }

            email = email.Trim();
            var customer = _customerRepo.GetByEmail(email);
            if (customer == null)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني غير مسجل.");
                return View();
            }

            var otp = GenerateOtp();
            var expiresAt = DateTime.Now.AddMinutes(10);

            var unused = _context.PasswordResetRequests.Where(r => r.Email == email && !r.IsUsed);
            foreach (var old in unused)
                old.IsUsed = true;

            _context.PasswordResetRequests.Add(new PasswordResetRequests
            {
                Email = email,
                OtpHash = HashOtp(otp),
                ExpiresAt = expiresAt,
                IsUsed = false
            });
            _context.SaveChanges();

            await _emailService.SendOtpAsync(email, otp);

            TempData["OtpEmail"] = email;
            return RedirectToAction(nameof(VerifyOtp));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult VerifyOtp()
        {
            var email = TempData["OtpEmail"] as string;
            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(ForgotPassword));

            ViewBag.Email = email;
            TempData.Keep("OtpEmail");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyOtp(string otp)
        {
            var email = TempData["OtpEmail"] as string;
            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(ForgotPassword));

            TempData.Keep("OtpEmail");

            if (string.IsNullOrWhiteSpace(otp))
            {
                ModelState.AddModelError(string.Empty, "أدخل رمز التحقق.");
                ViewBag.Email = email;
                return View();
            }

            var request = _context.PasswordResetRequests
                .Where(r => r.Email == email && !r.IsUsed && r.ExpiresAt > DateTime.Now)
                .OrderByDescending(r => r.Id)
                .FirstOrDefault();

            if (request == null || !VerifyOtpHash(otp.Trim(), request.OtpHash))
            {
                ModelState.AddModelError(string.Empty, "رمز التحقق غير صحيح أو منتهي الصلاحية.");
                ViewBag.Email = email;
                return View();
            }

            TempData["OtpVerified"] = true;
            return RedirectToAction(nameof(ResetPassword));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword()
        {
            var email = TempData["OtpEmail"] as string;
            if (string.IsNullOrWhiteSpace(email) || TempData["OtpVerified"] as bool? != true)
                return RedirectToAction(nameof(ForgotPassword));

            ViewBag.Email = email;
            TempData.Keep("OtpEmail");
            TempData.Keep("OtpVerified");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(string otp, string newPassword, string confirmPassword)
        {
            var email = TempData["OtpEmail"] as string;
            if (string.IsNullOrWhiteSpace(email) || TempData["OtpVerified"] as bool? != true)
                return RedirectToAction(nameof(ForgotPassword));

            ViewBag.Email = email;
            TempData.Keep("OtpEmail");
            TempData.Keep("OtpVerified");

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور الجديدة يجب أن تكون 6 أحرف على الأقل.");
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError(string.Empty, "تأكيد كلمة المرور غير متطابق.");
                return View();
            }

            if (string.IsNullOrWhiteSpace(otp))
            {
                ModelState.AddModelError(string.Empty, "رمز التحقق مطلوب.");
                return View();
            }

            var request = _context.PasswordResetRequests
                .Where(r => r.Email == email && !r.IsUsed && r.ExpiresAt > DateTime.Now)
                .OrderByDescending(r => r.Id)
                .FirstOrDefault();

            if (request == null || !VerifyOtpHash(otp.Trim(), request.OtpHash))
            {
                ModelState.AddModelError(string.Empty, "رمز التحقق غير صحيح أو منتهي الصلاحية.");
                return View();
            }

            var customer = _customerRepo.GetByEmail(email);
            if (customer == null)
                return RedirectToAction(nameof(ForgotPassword));

            customer.PasswordHash = HashPassword(newPassword);
            _customerRepo.Update(customer);
            _customerRepo.Save();

            request.IsUsed = true;
            request.UsedAt = DateTime.Now;
            _context.SaveChanges();

            TempData.Clear();
            return RedirectToAction(nameof(Login), new { reseted = true });
        }

        private bool IsCustomer()
        {
            return User.Identity?.IsAuthenticated == true && User.IsInRole("Customer");
        }

        private IActionResult RedirectToCustomerLogin()
        {
            var returnUrl = Request.Path.HasValue ? Request.Path.Value : string.Empty;
            return RedirectToAction("Login", "Account",
                new { area = "Customer", returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GoogleLogin(string credential, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(credential))
            {
                ModelState.AddModelError(string.Empty, "بيانات تسجيل الدخول غير صالحة.");
                return Json(new { success = false, message = "بيانات تسجيل الدخول غير صالحة." });
            }

            GoogleTokenInfo? payload;
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(15);
                var response = await client.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(credential)}");
                if (!response.IsSuccessStatusCode)
                {
                    return Json(new { success = false, message = "تعذر التحقق من حساب Google." });
                }
                payload = await response.Content.ReadFromJsonAsync<GoogleTokenInfo>();
            }
            catch
            {
                return Json(new { success = false, message = "تعذر الاتصال بخدمة Google." });
            }

            var expectedAudience = _configuration["Google:ClientId"];
            if (payload == null ||
                string.IsNullOrWhiteSpace(payload.Email) ||
                (payload.EmailVerified != true && payload.EmailVerified != null) ||
                (!string.IsNullOrWhiteSpace(expectedAudience) && payload.Audience != expectedAudience))
            {
                return Json(new { success = false, message = "تعذر التحقق من حساب Google." });
            }

            var email = payload.Email!.Trim();
            var customer = _customerRepo.GetByEmail(email);
            if (customer == null)
            {
                customer = new Customers
                {
                    Name = (payload.Name ?? email.Split('@')[0]).Trim(),
                    Phone = string.Empty,
                    Email = email,
                    PasswordHash = HashPassword(Guid.NewGuid().ToString("N")),
                    Points = 0
                };
                _customerRepo.Add(customer);
                _customerRepo.Save();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, customer.Name),
                new(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new(ClaimTypes.Email, customer.Email!),
                new(ClaimTypes.Role, "Customer")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
                });

            var redirect = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : Url.Action("Index", "Home", new { area = "Customer" });

            return Json(new { success = true, redirectUrl = redirect });
        }

        private sealed class GoogleTokenInfo
        {
            public string? Email { get; set; }
            public string? Name { get; set; }
            [JsonPropertyName("email_verified")]
            public bool? EmailVerified { get; set; }
            [JsonPropertyName("aud")]
            public string? Audience { get; set; }
        }

        private static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        private static string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        }

        private static string HashOtp(string otp)
        {
            return Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(otp)));
        }

        private static bool VerifyOtpHash(string otp, string? storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;
            try
            {
                var actual = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(otp)));
                return CryptographicOperations.FixedTimeEquals(
                    System.Text.Encoding.UTF8.GetBytes(actual),
                    System.Text.Encoding.UTF8.GetBytes(storedHash));
            }
            catch
            {
                return false;
            }
        }

        private static int GetCustomerId(ClaimsPrincipal user)
        {
            var idClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var id) ? id : 0;
        }

        private int GetCustomerId()
        {
            return GetCustomerId(User);
        }

        private static bool VerifyPassword(string password, string? stored)
        {
            if (string.IsNullOrWhiteSpace(stored))
                return false;

            var parts = stored.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
    }
}
