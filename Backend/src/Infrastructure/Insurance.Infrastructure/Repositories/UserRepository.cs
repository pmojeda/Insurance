using Insurance.Application.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Insurance.Infrastructure.Repositories;

// Implementación de IUserRepository usando ASP.NET Core Identity (UserManager + tabla de usuarios en PostgreSQL).
public sealed class UserRepository(UserManager<ApplicationUser> userManager) : IUserRepository
{
    public async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var applicationUser = await userManager.FindByEmailAsync(email);
        if (applicationUser is null)
            return null;
        return new User { Id = applicationUser.Id, Email = applicationUser.Email ?? email };
    }

    public async Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var applicationUser = await userManager.FindByIdAsync(user.Id.ToString());
        if (applicationUser is null)
            return false;
        return await userManager.CheckPasswordAsync(applicationUser, password);
    }
}
