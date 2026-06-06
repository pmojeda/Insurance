namespace Insurance.Web.Configuration;

/// <summary>
/// Opciones de configuración para la URL base de la API de seguros (sección "Api" en appsettings).
/// Patrón Options: se enlaza con <see cref="Microsoft.Extensions.Options.IOptions{TOptions}"/> en el registro de DI.
/// </summary>
public sealed class ApiSettings
{
    public const string SectionName = "Api";

    /// <summary>
    /// URL base del backend, por ejemplo https://localhost:7264/
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
}
