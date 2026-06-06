using Insurance.Application.Interfaces;
using Insurance.Domain.Services;
using Insurance.Infrastructure.Persistence.Mongo;
using Insurance.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Insurance.Infrastructure.Repositories;

// Implementación de IPricingRulesRepository: lee el documento activo de mayor versión desde MongoDB.
public sealed class PricingRulesRepository(MongoContext mongoContext) : IPricingRulesRepository
{
    public async Task<PricingRules?> GetActiveAsync(CancellationToken cancellationToken)
    {
        var filter = Builders<PricingRulesDocument>.Filter.Eq(x => x.IsActive, true);
        var sort = Builders<PricingRulesDocument>.Sort.Descending(x => x.Version);
        var rulesDocument = await mongoContext.PricingRules.Find(filter).Sort(sort).FirstOrDefaultAsync(cancellationToken);
        return rulesDocument is null ? null : MapToDomain(rulesDocument);
    }

    private static PricingRules MapToDomain(PricingRulesDocument rulesDocument) =>
        new()
        {
            Version = rulesDocument.Version,
            IsActive = rulesDocument.IsActive,
            BaseFactor = rulesDocument.BaseFactor,
            LocationAdjustments = rulesDocument.LocationAdjustments
                .Select(x => new LocationAdjustment(x.Province, x.Multiplier)).ToList(),
            PropertyTypeAdjustments = rulesDocument.PropertyTypeAdjustments
                .Select(x => new PropertyTypeAdjustment(x.Type, x.Multiplier)).ToList(),
            CoverageLevels = rulesDocument.CoverageLevels
                .Select(x => new CoverageLevelAdjustment(x.Level, x.Multiplier)).ToList()
        };
}
