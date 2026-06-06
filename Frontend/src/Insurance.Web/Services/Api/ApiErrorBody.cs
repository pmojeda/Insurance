namespace Insurance.Web.Services.Api;

/// <summary>
/// Modelo de deserialización del JSON de error que devuelve el middleware del backend (400, 401, 404, etc.).
/// No forma parte del swagger de éxito; refleja el formato real de ExceptionHandlingMiddleware.
/// </summary>
internal sealed class ApiErrorBody
{
    public string? TraceId { get; set; }
    public string? Title { get; set; }
    public string? Detail { get; set; }
    public IReadOnlyList<ApiValidationError>? Errors { get; set; }
}

/// <summary>
/// Elemento de la lista "errors" en respuestas 400 de validación del backend.
/// </summary>
internal sealed class ApiValidationError
{
    public string? Field { get; set; }
    public string? Message { get; set; }
}
