using Microsoft.EntityFrameworkCore;
using ReservationService.Models;

namespace ReservationService.Data;

public class ReservationDbContext : DbContext
{
    public ReservationDbContext(DbContextOptions<ReservationDbContext> options) : base(options)
    {
    }

    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Reservation>()
            .Property(r => r.Montant)
            .HasPrecision(10, 2);

        // Seed data pour tester
        modelBuilder.Entity<Reservation>().HasData(
            new Reservation
            {
                Id = 1,
                UserId = 1,
                ResourceId = 1,
                DateDebut = new DateTime(2026, 5, 1, 14, 0, 0, DateTimeKind.Utc),
                DateFin = new DateTime(2026, 5, 1, 16, 0, 0, DateTimeKind.Utc),
                Statut = "Confirmee",
                Montant = 150.00m,
                DateCreation = new DateTime(2026, 4, 18, 0, 0, 0, DateTimeKind.Utc),
                Notes = "Réunion équipe"
            }
        );
    }
}