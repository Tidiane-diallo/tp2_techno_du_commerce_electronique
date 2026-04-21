using AuthService.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Data;

// IdentityDbContext<ApplicationUser> nous donne automatiquement :
// - AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, etc.
// - Toutes les tables nécessaires pour l'authentification
public class AuthDbContext : IdentityDbContext<ApplicationUser>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // base.OnModelCreating configure toutes les tables Identity
        // On peut ajouter nos customisations après si besoin
    }
}