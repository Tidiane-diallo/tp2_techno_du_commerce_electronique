using System.ComponentModel.DataAnnotations;

namespace ReservationService.DTOs;

public class CreateReservationDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public int ResourceId { get; set; }

    [Required]
    public DateTime DateDebut { get; set; }

    [Required]
    public DateTime DateFin { get; set; }

    public decimal Montant { get; set; }

    public string? Notes { get; set; }
}

public class UpdateReservationDto
{
    [Required]
    public DateTime DateDebut { get; set; }

    [Required]
    public DateTime DateFin { get; set; }

    [Required]
    [MaxLength(50)]
    public string Statut { get; set; } = string.Empty;

    public decimal Montant { get; set; }

    public string? Notes { get; set; }
}

public class ReservationResponseDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ResourceId { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Statut { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public DateTime DateCreation { get; set; }
    public string? Notes { get; set; }
}