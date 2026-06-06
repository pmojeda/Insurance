namespace Insurance.Web.Services.Api.Contracts;

/// <summary>
/// Estado de una póliza según el contrato OpenAPI (enum serializado como string en JSON).
/// </summary>
public enum PolicyStatus
{
    Active,
    Cancelled
}
