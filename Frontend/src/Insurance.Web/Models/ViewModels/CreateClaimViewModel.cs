using System.ComponentModel.DataAnnotations;
using Insurance.Web.Services.Api.Contracts;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Insurance.Web.Models.ViewModels;

/// <summary>
/// ViewModel del alta de siniestro. El desplegable de pólizas se carga desde GET /api/policies.
/// </summary>
public sealed class CreateClaimViewModel
{
  [Required(ErrorMessage = "Seleccioná una póliza.")]
  [Display(Name = "Póliza")]
  public Guid PolicyId { get; set; }

  [Required(ErrorMessage = "La descripción es obligatoria.")]
  [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
  [Display(Name = "Descripción del siniestro")]
  public string Description { get; set; } = string.Empty;

  [Required(ErrorMessage = "El monto reportado es obligatorio.")]
  [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que cero.")]
  [Display(Name = "Monto reportado")]
  public decimal ReportedAmount { get; set; } = 15_000;

  public IEnumerable<SelectListItem> PolicyOptions { get; set; } = [];

  public Guid? CreatedClaimId { get; set; }
}
