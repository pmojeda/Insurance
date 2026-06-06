namespace Insurance.Application.Models;

// Instantánea de cotización persistida solo en MongoDB (incluye rulesVersion para auditoría).
public sealed class SavedQuote
{
    public Guid Id { get; init; }
    public int RulesVersion { get; init; }
    public decimal Premium { get; init; }
    public decimal InsuredValue { get; init; }
    public string Province { get; init; } = string.Empty;
    public string PropertyType { get; init; } = string.Empty;
    public string CoverageLevel { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
}
