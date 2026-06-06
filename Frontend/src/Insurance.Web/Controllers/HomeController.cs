using System.Diagnostics;
using Insurance.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Web.Controllers;

/// <summary>
/// Páginas estáticas de inicio y manejo de errores genéricos de MVC.
/// </summary>
public class HomeController : Controller
{
  public IActionResult Index() => View();

  [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
  public IActionResult Error() =>
    View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
