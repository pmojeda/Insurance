namespace Insurance.Domain.ValueObjects;

// Dirección postal como value object (record inmutable).
public sealed record Address(
    string Street,
    string City,
    string Province,
    string PostalCode,
    string Country);
