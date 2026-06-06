namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Respuesta JSON de POST /api/policies/{policyId}/cancel (esquema CancelPolicyOutput en swagger.json).
/// </summary>
public sealed class CancelPolicyOutput
{
    public Guid PolicyId { get; set; }
}
