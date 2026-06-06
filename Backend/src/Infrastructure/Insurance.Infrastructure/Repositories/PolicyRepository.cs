using Insurance.Application.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Infrastructure.Persistence.PostgreSql;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Infrastructure.Repositories;

// Implementación de IPolicyRepository sobre EF Core y PostgreSQL.
public sealed class PolicyRepository(AppDbContext databaseContext) : IPolicyRepository
{
    public async Task<IReadOnlyList<Policy>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        await databaseContext.Policies.AsNoTracking().Where(p => p.UserId == userId).ToListAsync(cancellationToken);

    public async Task<Policy?> GetByIdAsync(Guid policyId, CancellationToken cancellationToken) =>
        await databaseContext.Policies.FirstOrDefaultAsync(p => p.Id == policyId, cancellationToken);

    public async Task UpdateAsync(Policy policy, CancellationToken cancellationToken)
    {
        databaseContext.Policies.Update(policy);
        await databaseContext.SaveChangesAsync(cancellationToken);
    }
}
