namespace Insurance.Domain.ValueObjects;

// Monto monetario con código de moneda ISO (p. ej. ARS, USD). Value object inmutable (record).
public sealed record Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0, currency);
}
