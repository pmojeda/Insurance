using Insurance.Infrastructure.Configuration;
using Insurance.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Insurance.Infrastructure.Persistence.Mongo;

// Acceso a MongoDB: solo colecciones pricing_rules y quotes (ver docs/architecture.md).
// Patrón: wrapper sobre IMongoDatabase inyectado vía IOptions<MongoSettings>.
public sealed class MongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IOptions<MongoSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<PricingRulesDocument> PricingRules =>
        _database.GetCollection<PricingRulesDocument>("pricing_rules");

    public IMongoCollection<QuoteDocument> Quotes =>
        _database.GetCollection<QuoteDocument>("quotes");
}
