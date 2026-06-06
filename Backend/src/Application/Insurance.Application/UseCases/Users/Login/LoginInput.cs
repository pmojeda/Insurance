namespace Insurance.Application.UseCases.Users.Login;

// Entrada del caso de uso Login.
public sealed class LoginInput
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
