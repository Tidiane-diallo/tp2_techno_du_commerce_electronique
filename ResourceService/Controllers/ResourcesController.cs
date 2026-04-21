using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceService.Data;
using ResourceService.DTOs;
using ResourceService.Models;

namespace ResourceService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly ResourceDbContext _context;

    public ResourcesController(ResourceDbContext context)
    {
        _context = context;
    }

    // GET: api/resources
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResourceResponseDto>>> GetResources()
    {
        var list = await _context.Resources
            .Select(r => new ResourceResponseDto
            {
                Id = r.Id,
                Nom = r.Nom,
                Type = r.Type,
                Description = r.Description,
                Capacite = r.Capacite,
                PrixParHeure = r.PrixParHeure,
                Emplacement = r.Emplacement,
                EstDisponible = r.EstDisponible,
                DateCreation = r.DateCreation
            })
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/resources/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ResourceResponseDto>> GetResource(int id)
    {
        var r = await _context.Resources.FindAsync(id);
        if (r == null)
            return NotFound(new { message = $"Ressource {id} introuvable." });

        return Ok(new ResourceResponseDto
        {
            Id = r.Id,
            Nom = r.Nom,
            Type = r.Type,
            Description = r.Description,
            Capacite = r.Capacite,
            PrixParHeure = r.PrixParHeure,
            Emplacement = r.Emplacement,
            EstDisponible = r.EstDisponible,
            DateCreation = r.DateCreation
        });
    }

    // GET: api/resources/type/Salle  — filtrer par type
    [HttpGet("type/{type}")]
    public async Task<ActionResult<IEnumerable<ResourceResponseDto>>> GetByType(string type)
    {
        var list = await _context.Resources
            .Where(r => r.Type == type)
            .Select(r => new ResourceResponseDto
            {
                Id = r.Id,
                Nom = r.Nom,
                Type = r.Type,
                Description = r.Description,
                Capacite = r.Capacite,
                PrixParHeure = r.PrixParHeure,
                Emplacement = r.Emplacement,
                EstDisponible = r.EstDisponible,
                DateCreation = r.DateCreation
            })
            .ToListAsync();

        return Ok(list);
    }

    // POST: api/resources
    [HttpPost]
    public async Task<ActionResult<ResourceResponseDto>> CreateResource(CreateResourceDto dto)
    {
        var r = new Resource
        {
            Nom = dto.Nom,
            Type = dto.Type,
            Description = dto.Description,
            Capacite = dto.Capacite,
            PrixParHeure = dto.PrixParHeure,
            Emplacement = dto.Emplacement,
            EstDisponible = true,
            DateCreation = DateTime.UtcNow
        };

        _context.Resources.Add(r);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetResource), new { id = r.Id }, new ResourceResponseDto
        {
            Id = r.Id,
            Nom = r.Nom,
            Type = r.Type,
            Description = r.Description,
            Capacite = r.Capacite,
            PrixParHeure = r.PrixParHeure,
            Emplacement = r.Emplacement,
            EstDisponible = r.EstDisponible,
            DateCreation = r.DateCreation
        });
    }

    // PUT: api/resources/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateResource(int id, UpdateResourceDto dto)
    {
        var r = await _context.Resources.FindAsync(id);
        if (r == null)
            return NotFound(new { message = $"Ressource {id} introuvable." });

        r.Nom = dto.Nom;
        r.Type = dto.Type;
        r.Description = dto.Description;
        r.Capacite = dto.Capacite;
        r.PrixParHeure = dto.PrixParHeure;
        r.Emplacement = dto.Emplacement;
        r.EstDisponible = dto.EstDisponible;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/resources/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteResource(int id)
    {
        var r = await _context.Resources.FindAsync(id);
        if (r == null)
            return NotFound(new { message = $"Ressource {id} introuvable." });

        _context.Resources.Remove(r);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}