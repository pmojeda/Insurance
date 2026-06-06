using Insurance.Domain.Enums;

namespace Insurance.Domain.Entities;

// Póliza de seguro del hogar: vincula un usuario con la propiedad asegurada, cobertura y estado.
// Persistida en PostgreSQL vía EF Core (capa Infrastructure).
public sealed class Policy
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public InsuredProperty InsuredProperty { get; set; } = null!;
    public CoverageLevel CoverageLevel { get; set; }
    public PolicyStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
