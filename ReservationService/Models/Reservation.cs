using System.ComponentModel.DataAnnotations;

namespace ReservationService.Models;

public class Reservation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public int ResourceId { get; set; }

    [Required]
    public DateTime DateDebut { get; set; }

    [Required]
    public DateTime DateFin { get; set; }

    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = "EnAttente";

    public decimal Montant { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }
}