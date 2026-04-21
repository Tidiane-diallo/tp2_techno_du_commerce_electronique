using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.DTOs;
using PaymentService.Models;
using PaymentService.Services;

namespace PaymentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentDbContext _context;
    private readonly IStripeService _stripeService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        PaymentDbContext context,
        IStripeService stripeService,
        ILogger<PaymentsController> logger)
    {
        _context = context;
        _stripeService = stripeService;
        _logger = logger;
    }

    // POST: api/payments
    // Cree un PaymentIntent Stripe + enregistre le Payment en "EnAttente"
    [HttpPost]
    public async Task<ActionResult<PaymentIntentResponseDto>> CreatePayment(CreatePaymentDto dto)
    {
        try
        {
            // 1. Creer un PaymentIntent chez Stripe
            var intent = await _stripeService.CreatePaymentIntentAsync(
                dto.Montant, dto.Devise, dto.ReservationId, dto.UserId);

            // 2. Enregistrer en base avec le statut EnAttente
            var payment = new Payment
            {
                ReservationId = dto.ReservationId,
                UserId = dto.UserId,
                Montant = dto.Montant,
                Devise = dto.Devise,
                Statut = "EnAttente",
                StripePaymentIntentId = intent.Id,
                DateCreation = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // 3. Retourner le client_secret (utilise par le frontend avec Stripe.js)
            return Ok(new PaymentIntentResponseDto
            {
                PaymentId = payment.Id,
                ClientSecret = intent.ClientSecret,
                StripePaymentIntentId = intent.Id,
                Montant = payment.Montant,
                Statut = payment.Statut
            });
        }
        catch (Stripe.StripeException ex)
        {
            _logger.LogError(ex, "Erreur Stripe lors de la creation du paiement");
            return BadRequest(new { message = "Erreur Stripe : " + ex.Message });
        }
    }

    // POST: api/payments/confirm
    // Verifie le statut reel chez Stripe et met a jour le Payment local
    [HttpPost("confirm")]
    public async Task<ActionResult<PaymentResponseDto>> ConfirmPayment(ConfirmPaymentDto dto)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.StripePaymentIntentId == dto.StripePaymentIntentId);

        if (payment == null)
            return NotFound(new { message = "Paiement introuvable pour ce PaymentIntent." });

        try
        {
            // Interroger Stripe pour le statut reel
            var intent = await _stripeService.GetPaymentIntentAsync(dto.StripePaymentIntentId);

            // Mettre a jour le statut local selon la reponse de Stripe
            switch (intent.Status)
            {
                case "succeeded":
                    payment.Statut = "Reussi";
                    payment.DateConfirmation = DateTime.UtcNow;
                    break;

                case "processing":
                case "requires_payment_method":
                case "requires_confirmation":
                case "requires_action":
                    payment.Statut = "EnAttente";
                    break;

                case "canceled":
                    payment.Statut = "Annule";
                    break;

                default:
                    payment.Statut = "Echoue";
                    payment.MessageErreur = $"Statut Stripe inconnu : {intent.Status}";
                    break;
            }

            await _context.SaveChangesAsync();

            return Ok(ToResponseDto(payment));
        }
        catch (Stripe.StripeException ex)
        {
            _logger.LogError(ex, "Erreur Stripe lors de la confirmation");
            payment.Statut = "Echoue";
            payment.MessageErreur = ex.Message;
            await _context.SaveChangesAsync();
            return BadRequest(new { message = "Erreur Stripe : " + ex.Message });
        }
    }

    // GET: api/payments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentResponseDto>>> GetPayments()
    {
        var payments = await _context.Payments
            .Select(p => ToResponseDto(p))
            .ToListAsync();

        return Ok(payments);
    }

    // GET: api/payments/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentResponseDto>> GetPayment(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment == null)
            return NotFound(new { message = $"Paiement {id} introuvable." });

        return Ok(ToResponseDto(payment));
    }

    // GET: api/payments/reservation/5
    [HttpGet("reservation/{reservationId}")]
    public async Task<ActionResult<IEnumerable<PaymentResponseDto>>> GetByReservation(int reservationId)
    {
        var list = await _context.Payments
            .Where(p => p.ReservationId == reservationId)
            .Select(p => ToResponseDto(p))
            .ToListAsync();

        return Ok(list);
    }

    // Helper : convertir un Payment en DTO
    private static PaymentResponseDto ToResponseDto(Payment p) => new PaymentResponseDto
    {
        Id = p.Id,
        ReservationId = p.ReservationId,
        UserId = p.UserId,
        Montant = p.Montant,
        Devise = p.Devise,
        Statut = p.Statut,
        StripePaymentIntentId = p.StripePaymentIntentId,
        MessageErreur = p.MessageErreur,
        DateCreation = p.DateCreation,
        DateConfirmation = p.DateConfirmation
    };
}