using Insurance.Domain.Enums;
using Insurance.Domain.ValueObjects;

namespace Insurance.Domain.Entities;

// Vivienda asegurada en una póliza. Nombre InsuredProperty (no Property) para no confundir con EF Core Property(...).
public sealed class InsuredProperty
{
    public PropertyType Type { get; set; }
    public Address Address { get; set; } = null!;

    // Valor asegurado usado en el cálculo de prima (cotización y póliza).
    public decimal InsuredValue { get; set; }
}
