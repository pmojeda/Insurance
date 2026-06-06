namespace Insurance.Domain.Services;

// Conjunto de reglas de precios persistido en MongoDB; versionado con Version e IsActive.
// No contiene constantes de negocio: el documento activo define factores y multiplicadores en tiempo de cotización.
public sealed class PricingRules
{
    public int Version { get; set; }
    public bool IsActive { get; set; }
    public decimal BaseFactor { get; set; }
    public IReadOnlyList<LocationAdjustment> LocationAdjustments { get; set; } = [];
    public IReadOnlyList<PropertyTypeAdjustment> PropertyTypeAdjustments { get; set; } = [];
    public IReadOnlyList<CoverageLevelAdjustment> CoverageLevels { get; set; } = [];
}

// Ajuste por provincia (nombre de provincia + multiplicador).
public sealed record LocationAdjustment(string Province, decimal Multiplier);

// Ajuste por tipo de propiedad (nombre del enum como string + multiplicador).
public sealed record PropertyTypeAdjustment(string Type, decimal Multiplier);

// Ajuste por nivel de cobertura (nombre del enum como string + multiplicador).
public sealed record CoverageLevelAdjustment(string Level, decimal Multiplier);
