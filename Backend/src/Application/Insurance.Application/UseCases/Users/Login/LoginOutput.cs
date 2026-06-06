namespace Insurance.Application.UseCases.Users.Login;

// Salida del caso de uso Login (token JWT y expiración).
public sealed class LoginOutput
{
    public string AccessToken { get; init; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; init; }
}
