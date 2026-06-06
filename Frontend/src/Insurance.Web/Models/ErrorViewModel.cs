namespace Insurance.Web.Models;

/// <summary>
/// ViewModel de la página de error genérica de MVC (RequestId para correlación con logs).
/// </summary>
public class ErrorViewModel
{
  public string? RequestId { get; set; }

  public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
