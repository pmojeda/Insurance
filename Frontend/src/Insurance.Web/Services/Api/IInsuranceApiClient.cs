using Insurance.Web.Services.Api.Contracts;

namespace Insurance.Web.Services.Api;

/// <summary>
/// Fachada (Gateway) hacia los endpoints definidos en openapi/swagger.json.
/// Única abstracción que los controladores usan para hablar con el backend; sin lógica de negocio local.
/// </summary>
public interface IInsuranceApiClient
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<CreateQuoteResponse> CreateQuoteAsync(CreateQuoteRequest request, CancellationToken cancellationToken);
    Task<GetUserPoliciesOutput> GetUserPoliciesAsync(CancellationToken cancellationToken);
    Task<CancelPolicyOutput> CancelPolicyAsync(Guid policyId, CancellationToken cancellationToken);
    Task<CreateClaimResponse> CreateClaimAsync(CreateClaimRequest request, CancellationToken cancellationToken);
}
