using Insurance.Application.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Infrastructure.Persistence.PostgreSql;

namespace Insurance.Infrastructure.Repositories;

// Implementación de IClaimRepository: alta de siniestros en PostgreSQL vía EF Core.
public sealed class ClaimRepository(AppDbContext databaseContext) : IClaimRepository
{
    public async Task AddAsync(Claim claim, CancellationToken cancellationToken)
    {
        databaseContext.Claims.Add(claim);
        await databaseContext.SaveChangesAsync(cancellationToken);
    }
}
