using Insurance.Web.Configuration;
using Insurance.Web.Infrastructure.Http;
using Insurance.Web.Infrastructure.Session;
using Insurance.Web.Services.Api;
using Microsoft.AspNetCore.Http;

namespace Insurance.Web.Extensions;

/// <summary>
/// Métodos de extensión para registrar en DI los servicios del cliente de API y la sesión.
/// Mantiene Program.cs legible y agrupa el cableado técnico.
/// </summary>
public static class ServiceCollectionExtensions
{
  /// <summary>
  /// Registra HttpClient tipado, handler Bearer, almacén de token en sesión y opciones Api:BaseUrl.
  /// </summary>
  public static IServiceCollection AddInsuranceApiClient(this IServiceCollection services, IConfiguration configuration)
  {
    services.Configure<ApiSettings>(configuration.GetSection(ApiSettings.SectionName));

    var apiBaseUrl = configuration.GetSection(ApiSettings.SectionName).Get<ApiSettings>()?.BaseUrl
      ?? throw new InvalidOperationException($"Falta la sección '{ApiSettings.SectionName}:BaseUrl' en appsettings.");

    services.AddHttpContextAccessor();
    services.AddScoped<ISessionAuthTokenStore, SessionAuthTokenStore>();

    services.AddHttpClient<IInsuranceApiClient, InsuranceApiClient>(client =>
      {
        client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
      })
      .AddHttpMessageHandler<BearerTokenHandler>();

    services.AddTransient<BearerTokenHandler>();

    return services;
  }
}
