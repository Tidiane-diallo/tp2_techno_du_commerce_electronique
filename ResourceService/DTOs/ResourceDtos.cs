using System.ComponentModel.DataAnnotations;

namespace ResourceService.DTOs;

public class CreateResourceDto
{
    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int Capacite { get; set; }

    [Required]
    public decimal PrixParHeure { get; set; }

    public string? Emplacement { get; set; }
}

public class UpdateResourceDto
{
    [Required]
    [MaxLength(150)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int Capacite { get; set; }

    [Required]
    public decimal PrixParHeure { get; set; }

    public string? Emplacement { get; set; }

    public bool EstDisponible { get; set; }
}

public class ResourceResponseDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Capacite { get; set; }
    public decimal PrixParHeure { get; set; }
    public string? Emplacement { get; set; }
    public bool EstDisponible { get; set; }
    public DateTime DateCreation { get; set; }
}