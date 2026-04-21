using AuthService.DTOs;
using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        // Vérifier si l'email existe déjà
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return Conflict(new { message = "Un utilisateur avec cet email existe déjà." });
        }

        // Créer le nouvel utilisateur
        var user = new ApplicationUser
        {
            Email = dto.Email,
            UserName = dto.Email,  // on utilise l'email comme username
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            DateInscription = DateTime.UtcNow
        };

        // CreateAsync : hashe automatiquement le password et sauvegarde
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = "Échec de la création du compte.",
                errors = result.Errors.Select(e => e.Description)
            });
        }

        // Générer le token pour connexion immédiate
        var (token, expiration) = _tokenService.GenerateToken(user);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            Email = user.Email!,
            Nom = user.Nom,
            Prenom = user.Prenom
        });
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        // Chercher l'utilisateur par email
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });
        }

        // Vérifier le mot de passe
        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });
        }

        // Générer le token
        var (token, expiration) = _tokenService.GenerateToken(user);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            Email = user.Email!,
            Nom = user.Nom,
            Prenom = user.Prenom
        });
    }
}