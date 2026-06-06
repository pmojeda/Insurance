using Insurance.Domain.Enums;

namespace Insurance.Domain.Services;

// Datos de entrada para cotizar; todos los multiplicadores se resuelven contra PricingRules (MongoDB).
public sealed record QuoteData(
    decimal InsuredValue,
    string Province,
    PropertyType PropertyType,
    CoverageLevel CoverageLevel);
