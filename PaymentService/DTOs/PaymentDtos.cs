using System.ComponentModel.DataAnnotations;

namespace PaymentService.DTOs;

// Pour créer un paiement
public class CreatePaymentDto
{
    [Required]
    public int ReservationId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    [Range(0.50, 999999, ErrorMessage = "Le montant doit etre entre 0.50 et 999999.")]
    public decimal Montant { get; set; }

    public string Devise { get; set; } = "CAD";
}

// Réponse lors de la création — contient le client_secret pour le frontend
public class PaymentIntentResponseDto
{
    public int PaymentId { get; set; }
    public string ClientSecret { get; set; } = string.Empty;
    public string StripePaymentIntentId { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public string Statut { get; set; } = string.Empty;
}

// Pour confirmer un paiement cote serveur (apres retour de Stripe)
public class ConfirmPaymentDto
{
    [Required]
    public string StripePaymentIntentId { get; set; } = string.Empty;
}

// Réponse générale pour consulter un paiement
public class PaymentResponseDto
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int UserId { get; set; }
    public decimal Montant { get; set; }
    public string Devise { get; set; } = string.Empty;
    public string Statut { get; set; } = string.Empty;
    public string? StripePaymentIntentId { get; set; }
    public string? MessageErreur { get; set; }
    public DateTime DateCreation { get; set; }
    public DateTime? DateConfirmation { get; set; }
}