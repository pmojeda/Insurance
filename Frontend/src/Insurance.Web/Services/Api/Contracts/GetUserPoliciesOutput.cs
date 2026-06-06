namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Respuesta JSON de GET /api/policies (esquema GetUserPoliciesOutput en swagger.json).
/// </summary>
public sealed class GetUserPoliciesOutput
{
    public IReadOnlyList<PolicySummaryDto>? Policies { get; set; }
}
