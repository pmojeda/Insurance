namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Resumen de póliza en listados (esquema PolicySummaryDto en swagger.json).
/// </summary>
public sealed class PolicySummaryDto
{
    public Guid Id { get; set; }
    public PolicyStatus Status { get; set; }
    public CoverageLevel CoverageLevel { get; set; }
    public string? Province { get; set; }
    public decimal InsuredValue { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
