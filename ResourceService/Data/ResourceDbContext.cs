using Microsoft.EntityFrameworkCore;
using ResourceService.Models;
using System.Reflection.Emit;

namespace ResourceService.Data;

public class ResourceDbContext : DbContext
{
    public ResourceDbContext(DbContextOptions<ResourceDbContext> options) : base(options)
    {
    }

    public DbSet<Resource> Resources { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Resource>()
            .Property(r => r.PrixParHeure)
            .HasPrecision(10, 2);

        // Seed data
        modelBuilder.Entity<Resource>().HasData(
            new Resource
            {
                Id = 1,
                Nom = "Salle de conférence A",
                Type = "Salle",
                Description = "Salle pouvant accueillir jusqu'à 20 personnes, équipée de projecteur et tableau blanc.",
                Capacite = 20,
                PrixParHeure = 75.00m,
                Emplacement = "Pavillon principal, 2e étage",
                EstDisponible = true,
                DateCreation = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new Resource
            {
                Id = 2,
                Nom = "Chambre 101",
                Type = "Chambre",
                Description = "Chambre simple avec salle de bain privée.",
                Capacite = 1,
                PrixParHeure = 15.00m,
                Emplacement = "Résidence nord, 1er étage",
                EstDisponible = true,
                DateCreation = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new Resource
            {
                Id = 3,
                Nom = "Projecteur HD",
                Type = "Equipement",
                Description = "Projecteur Full HD avec câbles HDMI.",
                Capacite = 0,
                PrixParHeure = 10.00m,
                Emplacement = "Bureau technique",
                EstDisponible = true,
                DateCreation = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}