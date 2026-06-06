using FluentValidation;

namespace Insurance.Application.UseCases.Policies.GetUserPolicies;

// Reglas FluentValidation para GetUserPoliciesInput.
public sealed class GetUserPoliciesValidator : AbstractValidator<GetUserPoliciesInput>
{
    public GetUserPoliciesValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
