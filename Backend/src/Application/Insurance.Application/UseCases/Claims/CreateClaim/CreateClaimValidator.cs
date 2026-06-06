using FluentValidation;

namespace Insurance.Application.UseCases.Claims.CreateClaim;

// Reglas FluentValidation para CreateClaimInput.
public sealed class CreateClaimValidator : AbstractValidator<CreateClaimInput>
{
    public CreateClaimValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.PolicyId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.ReportedAmount).GreaterThan(0);
    }
}
