using FluentValidation;
using Insurance.Application.Interfaces;
using Insurance.Application.Models;
using Insurance.Domain.Services;

namespace Insurance.Application.UseCases.Quotes.CreateQuote;

// Caso de uso: generar cotización pública. Carga reglas activas de MongoDB, calcula prima con PricingEngine y guarda historial.
// Patrón: Use Case con primary constructor; dependencias inyectadas (repositorios, validador, motor de dominio).
public sealed class CreateQuoteUseCase(
    IPricingRulesRepository pricingRulesRepository,
    IQuoteRepository quoteRepository,
    PricingEngine pricingEngine,
    IValidator<CreateQuoteInput> validator)
{
    public async Task<CreateQuoteOutput> ExecuteAsync(CreateQuoteInput input, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        var rules = await pricingRulesRepository.GetActiveAsync(cancellationToken);
        if (rules is null)
            throw new InvalidOperationException("No active pricing rules are configured in MongoDB.");

        var data = new QuoteData(
            input.InsuredValue,
            input.Province,
            input.PropertyType,
            input.CoverageLevel);

        var premium = pricingEngine.Calculate(data, rules);
        var quoteId = Guid.NewGuid();

        await quoteRepository.InsertAsync(new SavedQuote
        {
            Id = quoteId,
            RulesVersion = rules.Version,
            Premium = premium,
            InsuredValue = input.InsuredValue,
            Province = input.Province,
            PropertyType = input.PropertyType.ToString(),
            CoverageLevel = input.CoverageLevel.ToString(),
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

        return new CreateQuoteOutput
        {
            QuoteId = quoteId,
            Premium = premium,
            RulesVersion = rules.Version
        };
    }
}
