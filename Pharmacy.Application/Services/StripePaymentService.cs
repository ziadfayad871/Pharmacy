using Stripe;
using Stripe.Checkout;

namespace Pharmacy.Application.Services
{
    public class StripePaymentService
    {
        private readonly string _secretKey;

        public StripePaymentService(string secretKey)
        {
            _secretKey = secretKey ?? string.Empty;
        }

        public bool IsEnabled => !string.IsNullOrWhiteSpace(_secretKey);

        public Session CreateCheckoutSession(
            IEnumerable<(string Name, decimal Amount, int Quantity)> items,
            string successUrl,
            string cancelUrl,
            string customerEmail,
            Dictionary<string, string> metadata)
        {
            var lineItems = items
                .Select(i => new SessionLineItemOptions
                {
                    Quantity = i.Quantity,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        UnitAmount = (long)Math.Round(i.Amount * 100),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = i.Name.Length > 250 ? i.Name[..250] : i.Name
                        }
                    }
                })
                .ToList();

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,
                CustomerEmail = string.IsNullOrWhiteSpace(customerEmail) ? null : customerEmail,
                LineItems = lineItems,
                Metadata = metadata,
                PaymentMethodTypes = ["card"]
            };

            var service = new SessionService(new StripeClient(_secretKey));
            return service.Create(options);
        }

        public Session? GetSession(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return null;

            var service = new SessionService(new StripeClient(_secretKey));
            return service.Get(sessionId);
        }

        public bool IsPaymentPaid(Session session)
        {
            return session != null &&
                   session.PaymentStatus == "paid" &&
                   session.Status == "complete";
        }
    }
}
