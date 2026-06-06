namespace Insurance.Application.UseCases.Quotes.CreateQuote;

// Salida del caso de uso CreateQuote.
public sealed class CreateQuoteOutput
{
    public Guid QuoteId { get; init; }
    public decimal Premium { get; init; }
    public int RulesVersion { get; init; }
}
