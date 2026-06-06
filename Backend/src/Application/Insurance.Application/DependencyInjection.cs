using FluentValidation;
using Insurance.Application.UseCases.Claims.CreateClaim;
using Insurance.Application.UseCases.Policies.CancelPolicy;
using Insurance.Application.UseCases.Policies.GetUserPolicies;
using Insurance.Application.UseCases.Quotes.CreateQuote;
using Insurance.Application.UseCases.Users.Login;
using Insurance.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Insurance.Application;

// Registro de casos de uso, PricingEngine (singleton) y validadores FluentValidation en el contenedor DI de ASP.NET Core.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<PricingEngine>();
        services.AddScoped<CreateQuoteUseCase>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<GetUserPoliciesUseCase>();
        services.AddScoped<CancelPolicyUseCase>();
        services.AddScoped<CreateClaimUseCase>();

        services.AddValidatorsFromAssemblyContaining<CreateQuoteValidator>();

        return services;
    }
}
