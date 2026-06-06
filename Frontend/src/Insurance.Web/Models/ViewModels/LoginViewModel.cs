using System.ComponentModel.DataAnnotations;

namespace Insurance.Web.Models.ViewModels;

/// <summary>
/// ViewModel del formulario de inicio de sesión (solo presentación; la API valida credenciales).
/// </summary>
public sealed class LoginViewModel
{
  [Required(ErrorMessage = "El correo es obligatorio.")]
  [EmailAddress(ErrorMessage = "Ingresá un correo válido.")]
  [Display(Name = "Correo electrónico")]
  public string Email { get; set; } = string.Empty;

  [Required(ErrorMessage = "La contraseña es obligatoria.")]
  [DataType(DataType.Password)]
  [Display(Name = "Contraseña")]
  public string Password { get; set; } = string.Empty;
}
