namespace Insurance.Infrastructure.Configuration;

// Opciones de JWT enlazadas desde appsettings (sección Jwt).
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    // Clave simétrica HS256; debe ser suficientemente larga para HMAC.
    public string SigningKey { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
