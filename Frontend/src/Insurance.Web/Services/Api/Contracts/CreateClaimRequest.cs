namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Cuerpo JSON de POST /api/claims (esquema CreateClaimRequest en swagger.json).
/// </summary>
public sealed class CreateClaimRequest
{
    public Guid PolicyId { get; set; }
    public string? Description { get; set; }
    public decimal ReportedAmount { get; set; }
}
