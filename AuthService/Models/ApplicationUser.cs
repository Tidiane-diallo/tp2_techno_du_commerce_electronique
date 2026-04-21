using Microsoft.AspNetCore.Identity;

namespace AuthService.Models;

// ApplicationUser hérite de IdentityUser qui contient déjà :
// - Id (string, GUID)
// - UserName
// - Email
// - PasswordHash  (toujours hashé, jamais en clair)
// - EmailConfirmed, PhoneNumber, LockoutEnd, etc.
//
// On ajoute ici nos propres champs métier.
public class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
}