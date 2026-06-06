namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Respuesta JSON de POST /api/auth/login (esquema LoginResponse en swagger.json).
/// </summary>
public sealed class LoginResponse
{
    public string? AccessToken { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
}
