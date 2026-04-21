using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Contrainte d'unicité sur l'email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Données de seed (données initiales pour tester)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Nom = "Diallo",
                Prenom = "Mamadou",
                Email = "mdiallo@uqar.ca",
                Telephone = "418-000-0000",
                DateInscription = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                EstActif = true
            }
        );
    }
}