using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservationService.Data;
using ReservationService.DTOs;
using ReservationService.Models;

namespace ReservationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly ReservationDbContext _context;

    public ReservationsController(ReservationDbContext context)
    {
        _context = context;
    }

    // GET: api/reservations
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationResponseDto>>> GetReservations()
    {
        var reservations = await _context.Reservations
            .Select(r => new ReservationResponseDto
            {
                Id = r.Id,
                UserId = r.UserId,
                ResourceId = r.ResourceId,
                DateDebut = r.DateDebut,
                DateFin = r.DateFin,
                Statut = r.Statut,
                Montant = r.Montant,
                DateCreation = r.DateCreation,
                Notes = r.Notes
            })
            .ToListAsync();

        return Ok(reservations);
    }

    // GET: api/reservations/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationResponseDto>> GetReservation(int id)
    {
        var r = await _context.Reservations.FindAsync(id);
        if (r == null)
            return NotFound(new { message = $"Réservation {id} introuvable." });

        return Ok(new ReservationResponseDto
        {
            Id = r.Id,
            UserId = r.UserId,
            ResourceId = r.ResourceId,
            DateDebut = r.DateDebut,
            DateFin = r.DateFin,
            Statut = r.Statut,
            Montant = r.Montant,
            DateCreation = r.DateCreation,
            Notes = r.Notes
        });
    }

    // GET: api/reservations/user/3  — réservations d'un user
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<ReservationResponseDto>>> GetByUser(int userId)
    {
        var list = await _context.Reservations
            .Where(r => r.UserId == userId)
            .Select(r => new ReservationResponseDto
            {
                Id = r.Id,
                UserId = r.UserId,
                ResourceId = r.ResourceId,
                DateDebut = r.DateDebut,
                DateFin = r.DateFin,
                Statut = r.Statut,
                Montant = r.Montant,
                DateCreation = r.DateCreation,
                Notes = r.Notes
            })
            .ToListAsync();

        return Ok(list);
    }

    // POST: api/reservations
    [HttpPost]
    public async Task<ActionResult<ReservationResponseDto>> CreateReservation(CreateReservationDto dto)
    {
        if (dto.DateFin <= dto.DateDebut)
            return BadRequest(new { message = "La date de fin doit être après la date de début." });

        var r = new Reservation
        {
            UserId = dto.UserId,
            ResourceId = dto.ResourceId,
            DateDebut = dto.DateDebut,
            DateFin = dto.DateFin,
            Statut = "EnAttente",
            Montant = dto.Montant,
            DateCreation = DateTime.UtcNow,
            Notes = dto.Notes
        };

        _context.Reservations.Add(r);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservation), new { id = r.Id }, new ReservationResponseDto
        {
            Id = r.Id,
            UserId = r.UserId,
            ResourceId = r.ResourceId,
            DateDebut = r.DateDebut,
            DateFin = r.DateFin,
            Statut = r.Statut,
            Montant = r.Montant,
            DateCreation = r.DateCreation,
            Notes = r.Notes
        });
    }

    // PUT: api/reservations/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReservation(int id, UpdateReservationDto dto)
    {
        var r = await _context.Reservations.FindAsync(id);
        if (r == null)
            return NotFound(new { message = $"Réservation {id} introuvable." });

        if (dto.DateFin <= dto.DateDebut)
            return BadRequest(new { message = "La date de fin doit être après la date de début." });

        r.DateDebut = dto.DateDebut;
        r.DateFin = dto.DateFin;
        r.Statut = dto.Statut;
        r.Montant = dto.Montant;
        r.Notes = dto.Notes;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/reservations/5  — annulation
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var r = await _context.Reservations.FindAsync(id);
        if (r == null)
            return NotFound(new { message = $"Réservation {id} introuvable." });

        // Annulation logique plutôt que suppression physique
        r.Statut = "Annulee";
        await _context.SaveChangesAsync();
        return NoContent();
    }
}