using FluentValidation;

namespace Insurance.Application.UseCases.Users.Login;

// Reglas FluentValidation para LoginInput.
public sealed class LoginValidator : AbstractValidator<LoginInput>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
