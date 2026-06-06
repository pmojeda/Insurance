using Insurance.Domain.Entities;

namespace Insurance.Application.Interfaces;

// Alta de siniestros en PostgreSQL.
public interface IClaimRepository
{
    Task AddAsync(Claim claim, CancellationToken cancellationToken);
}
