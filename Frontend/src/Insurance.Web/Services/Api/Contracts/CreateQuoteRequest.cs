namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Cuerpo JSON de POST /api/quotes (esquema CreateQuoteRequest en swagger.json).
/// </summary>
public sealed class CreateQuoteRequest
{
    public decimal InsuredValue { get; set; }
    public string? Province { get; set; }
    public PropertyType PropertyType { get; set; }
    public CoverageLevel CoverageLevel { get; set; }
}
