namespace Insurance.Application.UseCases.Policies.CancelPolicy;

// Entrada del caso de uso CancelPolicy.
public sealed class CancelPolicyInput
{
    public Guid UserId { get; set; }
    public Guid PolicyId { get; set; }
}
