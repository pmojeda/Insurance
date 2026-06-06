namespace Insurance.Application.Exceptions;

// No autorizado (credenciales o ownership); el middleware HTTP lo traduce a 401.
public sealed class UnauthorizedAppException(string message) : Exception(message);
