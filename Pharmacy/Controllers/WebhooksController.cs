using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.DTOs;
using Pharmacy.Application.Services;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Controllers
{
    [Route("Webhooks")]
    public class WebhooksController : Controller
    {
        private readonly PharmacyDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly CheckoutOrderService _checkoutOrderService;

        public WebhooksController(
            PharmacyDbContext context,
            IConfiguration configuration,
            CheckoutOrderService checkoutOrderService)
        {
            _context = context;
            _configuration = configuration;
            _checkoutOrderService = checkoutOrderService;
        }

        [HttpPost("Stripe")]
        [AllowAnonymous]
        public async Task<IActionResult> StripeWebhook()
        {
            string json;
            using (var reader = new StreamReader(Request.Body))
                json = await reader.ReadToEndAsync();

            Stripe.Event stripeEvent;
            var secret = _configuration["Stripe:WebhookSecret"];
            try
            {
                stripeEvent = string.IsNullOrWhiteSpace(secret)
                    ? Stripe.EventUtility.ParseEvent(json, throwOnApiVersionMismatch: false)
                    : Stripe.EventUtility.ConstructEvent(
                        json,
                        Request.Headers["Stripe-Signature"],
                        secret,
                        throwOnApiVersionMismatch: false);
            }
            catch (Stripe.StripeException)
            {
                return BadRequest("Invalid signature");
            }

            if (stripeEvent.Type == "checkout.session.completed" &&
                stripeEvent.Data.Object is Stripe.Checkout.Session session &&
                session.PaymentStatus == "paid")
            {
                var pending = _context.PendingPayments
                    .FirstOrDefault(p => p.StripeSessionId == session.Id);

                if (pending != null && pending.Status == "Pending")
                {
                    pending.Status = "Processing";
                    _context.SaveChanges();

                    try
                    {
                        var cartItems = JsonSerializer.Deserialize<List<CartItem>>(pending.CartJson)
                            ?? new List<CartItem>();

                        _checkoutOrderService.CreateSale(
                            pending.CustomerId,
                            pending.Address,
                            pending.Notes,
                            pending.PaymentMethod,
                            cartItems);

                        pending.Status = "Completed";
                        pending.ProcessedAt = DateTime.Now;
                    }
                    catch
                    {
                        pending.Status = "Failed";
                    }

                    _context.SaveChanges();
                    FlowLog($"Webhook: processed pending={pending.Id} sid={session.Id} status={pending.Status}");
                }
                else
                {
                    var pendingStat = pending == null ? "none" : pending.Status;
                    FlowLog($"Webhook: event sid={session.Id} pendingFound={pending != null} status={pendingStat} -> noop");
                }
            }
            else
            {
                FlowLog($"Webhook: event type={stripeEvent.Type} paid={(stripeEvent.Data.Object as Stripe.Checkout.Session)?.PaymentStatus} -> skipped");
            }

            return Ok();
        }

        private static void FlowLog(string message)
        {
            try
            {
                var path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Pharmacy", "stripe-flow.log");
                var dir = Path.GetDirectoryName(path);
                if (dir != null)
                    Directory.CreateDirectory(dir);
                System.IO.File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}");
            }
            catch
            {
                // logging is best-effort
            }
        }
    }
}
