using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Insurance.Infrastructure.Persistence.Mongo.Documents;

// Documento BSON de una cotización guardada en la colección quotes.
public sealed class QuoteDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("rulesVersion")]
    public int RulesVersion { get; set; }

    [BsonElement("premium")]
    public decimal Premium { get; set; }

    [BsonElement("insuredValue")]
    public decimal InsuredValue { get; set; }

    [BsonElement("province")]
    public string Province { get; set; } = string.Empty;

    [BsonElement("propertyType")]
    public string PropertyType { get; set; } = string.Empty;

    [BsonElement("coverageLevel")]
    public string CoverageLevel { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
}
