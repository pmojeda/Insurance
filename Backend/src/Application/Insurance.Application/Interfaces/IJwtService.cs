namespace Insurance.Application.Interfaces;

// Emite tokens JWT firmados para autenticación en la API.
public interface IJwtService
{
    (string Token, DateTimeOffset ExpiresAt) CreateTokenWithExpiry(Guid userId, string email);
}
