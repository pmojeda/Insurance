using Insurance.Domain.Services;

namespace Insurance.Application.Interfaces;

// Lee el documento único de reglas de precios activas desde MongoDB (o null si no hay ninguno).
public interface IPricingRulesRepository
{
    Task<PricingRules?> GetActiveAsync(CancellationToken cancellationToken);
}
