namespace Insurance.Domain.Entities;

// Usuario mínimo de dominio; credenciales y hash viven en ASP.NET Identity (Infrastructure).
public sealed class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
}
