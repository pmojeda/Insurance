using Insurance.Domain.Entities;

namespace Insurance.Application.Interfaces;

// Acceso a pólizas en PostgreSQL (consulta y actualización).
public interface IPolicyRepository
{
    Task<IReadOnlyList<Policy>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<Policy?> GetByIdAsync(Guid policyId, CancellationToken cancellationToken);
    Task UpdateAsync(Policy policy, CancellationToken cancellationToken);
}
