using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthService.Models;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Services;

public interface ITokenService
{
    (string token, DateTime expiration) GenerateToken(ApplicationUser user);
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public (string token, DateTime expiration) GenerateToken(ApplicationUser user)
    {
        // 1. Lire la configuration JWT depuis appsettings.json
        var jwtSection = _config.GetSection("Jwt");
        var secretKey = jwtSection["Key"]!;
        var issuer = jwtSection["Issuer"]!;
        var audience = jwtSection["Audience"]!;
        var expireMinutes = int.Parse(jwtSection["ExpireMinutes"] ?? "60");

        // 2. Créer les "claims" = informations que le token contiendra
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("nom", user.Nom),
            new Claim("prenom", user.Prenom)
        };

        // 3. Préparer la clé de signature (symétrique, HS256)
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 4. Construire le token
        var expiration = DateTime.UtcNow.AddMinutes(expireMinutes);
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        // 5. Sérialiser en string "xxxxx.yyyyy.zzzzz"
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return (tokenString, expiration);
    }
}