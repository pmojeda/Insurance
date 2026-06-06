using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Insurance.Infrastructure.Persistence.Mongo.Documents;

// Documento de reglas de precios versionadas en la colección pricing_rules.
public sealed class PricingRulesDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("version")]
    public int Version { get; set; }

    [BsonElement("isActive")]
    public bool IsActive { get; set; }

    [BsonElement("baseFactor")]
    public decimal BaseFactor { get; set; }

    [BsonElement("locationAdjustments")]
    public List<LocationAdjustmentDoc> LocationAdjustments { get; set; } = [];

    [BsonElement("propertyTypeAdjustments")]
    public List<PropertyTypeAdjustmentDoc> PropertyTypeAdjustments { get; set; } = [];

    [BsonElement("coverageLevels")]
    public List<CoverageLevelDoc> CoverageLevels { get; set; } = [];
}

public sealed class LocationAdjustmentDoc
{
    [BsonElement("province")]
    public string Province { get; set; } = string.Empty;

    [BsonElement("multiplier")]
    public decimal Multiplier { get; set; }
}

public sealed class PropertyTypeAdjustmentDoc
{
    [BsonElement("type")]
    public string Type { get; set; } = string.Empty;

    [BsonElement("multiplier")]
    public decimal Multiplier { get; set; }
}

public sealed class CoverageLevelDoc
{
    [BsonElement("level")]
    public string Level { get; set; } = string.Empty;

    [BsonElement("multiplier")]
    public decimal Multiplier { get; set; }
}
