using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;

namespace Pharmacy.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AccountController : Controller
    {
        private readonly ICustomerRepository _customerRepo;

        public AccountController(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });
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
        public IActionResult Login(bool? registered = false, string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });

            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Registered"] = registered;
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

        private static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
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
