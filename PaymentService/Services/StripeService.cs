using Stripe;

namespace PaymentService.Services;

public interface IStripeService
{
    Task<PaymentIntent> CreatePaymentIntentAsync(decimal montant, string devise, int reservationId, int userId);
    Task<PaymentIntent> GetPaymentIntentAsync(string paymentIntentId);
}

public class StripeService : IStripeService
{
    public StripeService(IConfiguration config)
    {
        // Configurer la cle secrete Stripe au demarrage
        StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
    }

    public async Task<PaymentIntent> CreatePaymentIntentAsync(
        decimal montant, string devise, int reservationId, int userId)
    {
        var options = new PaymentIntentCreateOptions
        {
            // Stripe travaille en plus petite unite (cents)
            Amount = (long)(montant * 100),
            Currency = devise.ToLower(),
            PaymentMethodTypes = new List<string> { "card" },
            Metadata = new Dictionary<string, string>
            {
                { "reservationId", reservationId.ToString() },
                { "userId", userId.ToString() }
            }
        };

        var service = new PaymentIntentService();
        return await service.CreateAsync(options);
    }

    public async Task<PaymentIntent> GetPaymentIntentAsync(string paymentIntentId)
    {
        var service = new PaymentIntentService();
        return await service.GetAsync(paymentIntentId);
    }
}