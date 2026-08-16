using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Tutor)] public sealed class TutoriasController(ITutoriasService service) : Controller { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); [HttpGet] public IActionResult Registrar(Guid citaId) { ViewBag.CitaId = citaId; return View(); } [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Registrar(Guid citaId, CrearTutoria request, CancellationToken ct) { await service.RegistrarTutoriaAsync(citaId, UserId, request, ct); TempData["Success"] = "Tutoria registrada."; return RedirectToAction("Index", "Agenda"); } }
