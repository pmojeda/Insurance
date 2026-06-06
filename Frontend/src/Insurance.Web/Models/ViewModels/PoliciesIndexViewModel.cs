using Insurance.Web.Services.Api.Contracts;

namespace Insurance.Web.Models.ViewModels;

/// <summary>
/// ViewModel de la lista de pólizas del usuario (GET /api/policies).
/// </summary>
public sealed class PoliciesIndexViewModel
{
  public IReadOnlyList<PolicySummaryDto> Policies { get; init; } = [];
}
