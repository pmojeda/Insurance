namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Respuesta JSON de POST /api/claims (esquema CreateClaimResponse en swagger.json).
/// </summary>
public sealed class CreateClaimResponse
{
    public Guid ClaimId { get; set; }
}
