using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Insurance.Application.Interfaces;
using Insurance.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Insurance.Infrastructure.Services;

// Implementación de IJwtService: firma HS256 con clave simétrica desde configuración (IOptions<JwtSettings>).
public sealed class JwtService(IOptions<JwtSettings> options) : IJwtService
{
    private readonly JwtSettings _jwt = options.Value;

    public (string Token, DateTimeOffset ExpiresAt) CreateTokenWithExpiry(Guid userId, string email)
    {
        if (string.IsNullOrWhiteSpace(_jwt.SigningKey))
            throw new InvalidOperationException("Jwt:SigningKey is not configured.");

        var expires = DateTimeOffset.UtcNow.AddMinutes(_jwt.ExpiryMinutes <= 0 ? 60 : _jwt.ExpiryMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));

        // Claims estándar JWT: sub (id usuario), email y jti (id único del token).
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: now,
            expires: expires.UtcDateTime,
            signingCredentials: creds);

        var handler = new JwtSecurityTokenHandler();
        return (handler.WriteToken(token), expires);
    }
}
