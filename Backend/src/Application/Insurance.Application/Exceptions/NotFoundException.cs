namespace Insurance.Application.Exceptions;

// Recurso no encontrado; el middleware HTTP lo traduce a 404.
public sealed class NotFoundException(string message) : Exception(message);
