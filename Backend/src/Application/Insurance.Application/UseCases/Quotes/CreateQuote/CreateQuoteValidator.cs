using FluentValidation;

namespace Insurance.Application.UseCases.Quotes.CreateQuote;

// Reglas FluentValidation para CreateQuoteInput.
public sealed class CreateQuoteValidator : AbstractValidator<CreateQuoteInput>
{
    public CreateQuoteValidator()
    {
        RuleFor(x => x.InsuredValue).GreaterThan(0);
        RuleFor(x => x.Province).NotEmpty().MaximumLength(120);
        RuleFor(x => x.PropertyType).IsInEnum();
        RuleFor(x => x.CoverageLevel).IsInEnum();
    }
}
