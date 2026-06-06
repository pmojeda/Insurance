using Insurance.Domain.Enums;

namespace Insurance.Domain.Entities;

// Siniestro/reclamo asociado a una póliza; solo el dueño de la póliza puede crearlo (validado en Application).
public sealed class Claim
{
    public Guid Id { get; set; }
    public Guid PolicyId { get; set; }
    public Guid UserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal ReportedAmount { get; set; }
    public ClaimStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
