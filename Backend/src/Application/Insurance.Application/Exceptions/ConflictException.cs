namespace Insurance.Application.Exceptions;

// Conflicto de estado de negocio; el middleware HTTP lo traduce a 409.
public sealed class ConflictException(string message) : Exception(message);
