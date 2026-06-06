namespace Insurance.Application.UseCases.Claims.CreateClaim;

// Entrada del caso de uso CreateClaim.
public sealed class CreateClaimInput
{
    public Guid UserId { get; set; }
    public Guid PolicyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal ReportedAmount { get; set; }
}
