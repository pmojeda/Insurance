using Insurance.Domain.Enums;

namespace Insurance.Application.UseCases.Policies.GetUserPolicies;

// Salida del caso de uso GetUserPolicies.
public sealed class GetUserPoliciesOutput
{
    public IReadOnlyList<PolicySummaryDto> Policies { get; init; } = [];
}

// Resumen de una póliza para listados.
public sealed class PolicySummaryDto
{
    public Guid Id { get; init; }
    public PolicyStatus Status { get; init; }
    public CoverageLevel CoverageLevel { get; init; }
    public string Province { get; init; } = string.Empty;
    public decimal InsuredValue { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
