using System.ComponentModel.DataAnnotations;

namespace ResourceService.Models;

public class Resource
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;  // Chambre, Salle, Equipement, Evenement

    [MaxLength(500)]
    public string? Description { get; set; }

    public int Capacite { get; set; }

    [Required]
    public decimal PrixParHeure { get; set; }

    [MaxLength(200)]
    public string? Emplacement { get; set; }

    public bool EstDisponible { get; set; } = true;

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}