using Insurance.Domain.Entities;

namespace Insurance.Application.Interfaces;

// Abstrae acceso a usuarios y validación de contraseña (implementado con Identity en Infrastructure).
public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken);
}
