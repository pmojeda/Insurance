using FluentValidation;
using Insurance.Application.Exceptions;
using Insurance.Application.Interfaces;

namespace Insurance.Application.UseCases.Users.Login;

// Caso de uso: autenticación por email/contraseña y emisión de JWT.
// No expone si falló el email o la contraseña (mismo mensaje) por seguridad básica.
public sealed class LoginUseCase(
    IUserRepository userRepository,
    IJwtService jwtService,
    IValidator<LoginInput> validator)
{
    public async Task<LoginOutput> ExecuteAsync(LoginInput input, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        var user = await userRepository.FindByEmailAsync(input.Email, cancellationToken);
        if (user is null)
            throw new UnauthorizedAppException("Invalid credentials.");

        var ok = await userRepository.CheckPasswordAsync(user, input.Password, cancellationToken);
        if (!ok)
            throw new UnauthorizedAppException("Invalid credentials.");

        var (token, expires) = jwtService.CreateTokenWithExpiry(user.Id, user.Email);
        return new LoginOutput { AccessToken = token, ExpiresAt = expires };
    }
}
