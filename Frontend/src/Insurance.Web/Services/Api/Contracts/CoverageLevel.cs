namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Nivel de cobertura según el contrato OpenAPI (enum serializado como string en JSON).
/// </summary>
public enum CoverageLevel
{
    Basic,
    Premium
}
