using Microsoft.AspNetCore.Identity;

namespace Insurance.Infrastructure.Identity;

// Entidad de usuario de Identity (Guid como clave); credenciales en PostgreSQL.
public sealed class ApplicationUser : IdentityUser<Guid>
{
}
