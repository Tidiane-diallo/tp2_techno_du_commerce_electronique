using System.ComponentModel.DataAnnotations;

namespace PaymentService.Models;

public class Payment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ReservationId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public decimal Montant { get; set; }

    [Required]
    [MaxLength(3)]
    public string Devise { get; set; } = "CAD";

    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = "EnAttente";
    // EnAttente, Reussi, Echoue, Rembourse

    [MaxLength(200)]
    public string? StripePaymentIntentId { get; set; }

    [MaxLength(500)]
    public string? MessageErreur { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public DateTime? DateConfirmation { get; set; }
}