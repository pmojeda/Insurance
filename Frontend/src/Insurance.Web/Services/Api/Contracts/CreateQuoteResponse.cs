namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Respuesta JSON de POST /api/quotes (esquema CreateQuoteResponse en swagger.json).
/// </summary>
public sealed class CreateQuoteResponse
{
    public Guid QuoteId { get; set; }
    public decimal Premium { get; set; }
    public int RulesVersion { get; set; }
}
