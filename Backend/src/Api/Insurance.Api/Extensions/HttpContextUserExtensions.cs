using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Insurance.Api.Extensions;

// Extensiones para leer el id de usuario autenticado desde los claims del JWT.
public static class HttpContextUserExtensions
{
    // Busca sub o NameIdentifier y lo parsea a Guid; falla si el token no trae un id válido.
    public static Guid GetUserIdOrThrow(this ClaimsPrincipal user)
    {
        var subjectClaim = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (string.IsNullOrEmpty(subjectClaim) || !Guid.TryParse(subjectClaim, out var userId))
            throw new InvalidOperationException("User id claim is missing or invalid.");
        return userId;
    }
}
