using System.ComponentModel.DataAnnotations;
using Insurance.Web.Services.Api.Contracts;

namespace Insurance.Web.Models.ViewModels;

/// <summary>
/// ViewModel del formulario de cotización pública. Los valores se mapean a CreateQuoteRequest de la API.
/// </summary>
public sealed class CreateQuoteViewModel
{
  [Required(ErrorMessage = "El valor asegurado es obligatorio.")]
  [Range(1, double.MaxValue, ErrorMessage = "El valor asegurado debe ser mayor que cero.")]
  [Display(Name = "Valor asegurado")]
  public decimal InsuredValue { get; set; } = 100_000;

  [Required(ErrorMessage = "La provincia es obligatoria.")]
  [Display(Name = "Provincia")]
  public string Province { get; set; } = "Buenos Aires";

  [Required]
  [Display(Name = "Tipo de propiedad")]
  public PropertyType PropertyType { get; set; } = PropertyType.House;

  [Required]
  [Display(Name = "Nivel de cobertura")]
  public CoverageLevel CoverageLevel { get; set; } = CoverageLevel.Basic;

  /// <summary>
  /// Resultado de la última cotización exitosa (se rellena tras POST /api/quotes).
  /// </summary>
  public CreateQuoteResultViewModel? Result { get; set; }
}

/// <summary>
/// Datos de cotización devueltos por la API para mostrar en la vista.
/// </summary>
public sealed class CreateQuoteResultViewModel
{
  public Guid QuoteId { get; set; }
  public decimal Premium { get; set; }
  public int RulesVersion { get; set; }
}
