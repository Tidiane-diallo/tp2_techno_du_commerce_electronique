using System.ComponentModel.DataAnnotations;

namespace UserService.DTOs;

// DTO pour créer un utilisateur (pas d'Id, pas de DateInscription)
public class CreateUserDto
{
    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Telephone { get; set; }
}

// DTO pour modifier un utilisateur
public class UpdateUserDto
{
    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Telephone { get; set; }

    public bool EstActif { get; set; }
}

// DTO pour renvoyer un utilisateur (lecture)
public class UserResponseDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public DateTime DateInscription { get; set; }
    public bool EstActif { get; set; }
}