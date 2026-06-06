using FluentAssertions;
using Insurance.Domain.Enums;
using Insurance.Domain.Services;

namespace Insurance.UnitTests.Domain;

// Pruebas del motor de dominio puro (sin repositorios ni ASP.NET).
public sealed class PricingEngineTests
{
    private readonly PricingEngine _engine = new();

    // Prima = valor × base × mult provincia × mult tipo × mult cobertura (todo desde PricingRules).
    [Fact]
    public void Calculate_uses_only_rule_tables_no_hardcoded_tiers()
    {
        var rules = new PricingRules
        {
            Version = 1,
            IsActive = true,
            BaseFactor = 0.002m,
            LocationAdjustments = [new LocationAdjustment("Buenos Aires", 1.2m)],
            PropertyTypeAdjustments = [new PropertyTypeAdjustment("House", 1.1m)],
            CoverageLevels = [new CoverageLevelAdjustment("Basic", 1.0m)]
        };

        var data = new QuoteData(100_000m, "Buenos Aires", PropertyType.House, CoverageLevel.Basic);
        var premium = _engine.Calculate(data, rules);

        // 100_000 * 0.002 * 1.2 * 1.1 * 1.0 = 264
        premium.Should().Be(264.00m);
    }

    // Si no hay fila para provincia/tipo/cobertura, cada multiplicador ausente vale 1.
    [Fact]
    public void Calculate_defaults_missing_dimension_to_multiplier_one()
    {
        var rules = new PricingRules
        {
            Version = 1,
            IsActive = true,
            BaseFactor = 0.01m,
            LocationAdjustments = [],
            PropertyTypeAdjustments = [],
            CoverageLevels = []
        };

        var data = new QuoteData(10_000m, "Unknown", PropertyType.Apartment, CoverageLevel.Premium);
        var premium = _engine.Calculate(data, rules);

        premium.Should().Be(100.00m);
    }
}
