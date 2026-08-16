using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
using Tutorias.Web.Models;

namespace Tutorias.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(PanelAdministracion), "Home") });
        if (User.IsInRole(Roles.Administrador)) return RedirectToAction(nameof(PanelAdministracion));
        if (User.IsInRole(Roles.Tutor)) return RedirectToAction(nameof(PanelTutor));
        if (User.IsInRole(Roles.Estudiante)) return RedirectToAction(nameof(PanelEstudiante));
        if (User.IsInRole(Roles.Coordinador)) return RedirectToAction("Index", "Indicadores");
        return Forbid();
    }

    [Authorize(Roles = Roles.Administrador)]
    public IActionResult PanelAdministracion() => View();

    [Authorize(Roles = Roles.Estudiante)]
    public IActionResult PanelEstudiante() => View();

    [Authorize(Roles = Roles.Tutor)]
    public IActionResult PanelTutor() => View();

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
