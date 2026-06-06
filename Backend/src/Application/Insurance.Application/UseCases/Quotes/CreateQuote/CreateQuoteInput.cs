using Insurance.Domain.Enums;

namespace Insurance.Application.UseCases.Quotes.CreateQuote;

// Entrada del caso de uso CreateQuote.
public sealed class CreateQuoteInput
{
    public decimal InsuredValue { get; set; }
    public string Province { get; set; } = string.Empty;
    public PropertyType PropertyType { get; set; }
    public CoverageLevel CoverageLevel { get; set; }
}
