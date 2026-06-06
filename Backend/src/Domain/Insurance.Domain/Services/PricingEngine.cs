namespace Insurance.Domain.Services;

// Motor de precios puro de dominio: prima = valorAsegurado × factorBase × Π(multiplicadores de reglas).
// Patrón: servicio de dominio sin dependencias externas; las reglas vienen de MongoDB vía PricingRules, no están hardcodeadas.
// Si una dimensión (provincia, tipo, cobertura) no tiene fila coincidente, el multiplicador es 1 (comportamiento genérico, no un tier de producto fijo en código).
public sealed class PricingEngine
{
    public decimal Calculate(QuoteData data, PricingRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        if (data.InsuredValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(data), "Insured value must be positive.");

        // El factor base proviene únicamente del documento de reglas persistido.
        var premium = data.InsuredValue * rules.BaseFactor;

        var locationMult = ResolveMultiplier(
            rules.LocationAdjustments,
            a => string.Equals(a.Province, data.Province, StringComparison.OrdinalIgnoreCase),
            a => a.Multiplier);

        var propertyTypeName = data.PropertyType.ToString();
        var propertyMult = ResolveMultiplier(
            rules.PropertyTypeAdjustments,
            a => string.Equals(a.Type, propertyTypeName, StringComparison.OrdinalIgnoreCase),
            a => a.Multiplier);

        var coverageName = data.CoverageLevel.ToString();
        var coverageMult = ResolveMultiplier(
            rules.CoverageLevels,
            a => string.Equals(a.Level, coverageName, StringComparison.OrdinalIgnoreCase),
            a => a.Multiplier);

        premium *= locationMult * propertyMult * coverageMult;
        return Math.Round(premium, 2, MidpointRounding.AwayFromZero);
    }

    // Devuelve 1.0 cuando ninguna fila coincide: evita defaults de producto embebidos en C#.
    private static decimal ResolveMultiplier<T>(
        IReadOnlyList<T> rows,
        Func<T, bool> matches,
        Func<T, decimal> multiplier)
    {
        foreach (var row in rows)
        {
            if (matches(row))
                return multiplier(row);
        }

        return 1m;
    }
}
