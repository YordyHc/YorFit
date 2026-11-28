using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using YorFit.Domain.Entities;

namespace YorFit.Api.Security;

public sealed class JwtTokenService(string issuer, string audience, SymmetricSecurityKey signingKey)
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(60);

    public (string Token, DateTimeOffset ExpiresAt) CreateToken(User user, Role role)
    {
        var expiresAt = DateTimeOffset.UtcNow.Add(TokenLifetime);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.NombreUsuario),
            new Claim(ClaimTypes.Email, user.Email.Valor),
            new Claim(ClaimTypes.Role, role.Nombre)
        };
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
