namespace Insurance.Web.Services.Api;

/// <summary>
/// Excepción que envuelve un error HTTP devuelto por la API de seguros.
/// Permite a los controladores MVC mostrar mensajes en español sin parsear JSON en cada acción.
/// </summary>
public sealed class InsuranceApiException : Exception
{
    public InsuranceApiException(
        int statusCode,
        string title,
        string? detail,
        string? traceId,
        IReadOnlyList<(string Field, string Message)>? validationErrors = null)
        : base(detail ?? title)
    {
        StatusCode = statusCode;
        Title = title;
        Detail = detail;
        TraceId = traceId;
        ValidationErrors = validationErrors ?? [];
    }

    public int StatusCode { get; }
    public string Title { get; }
    public string? Detail { get; }
    public string? TraceId { get; }
    public IReadOnlyList<(string Field, string Message)> ValidationErrors { get; }

    /// <summary>
    /// Mensaje amigable para mostrar al usuario en la interfaz (en español).
    /// </summary>
    public string GetUserMessage()
    {
        if (ValidationErrors.Count > 0)
        {
            return string.Join(" ", ValidationErrors.Select(error => error.Message));
        }

        return StatusCode switch
        {
            401 => "No autorizado. Iniciá sesión de nuevo.",
            404 => Detail ?? "No se encontró el recurso solicitado.",
            409 => Detail ?? "Conflicto: la operación no se pudo completar.",
            503 => Detail ?? "El servicio no está disponible temporalmente.",
            _ => Detail ?? Title
        };
    }
}
