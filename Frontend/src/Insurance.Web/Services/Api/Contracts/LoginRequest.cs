namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Cuerpo JSON de POST /api/auth/login (esquema LoginRequest en swagger.json).
/// </summary>
public sealed class LoginRequest
{
    public string? Email { get; set; }
    public string? Password { get; set; }
}
