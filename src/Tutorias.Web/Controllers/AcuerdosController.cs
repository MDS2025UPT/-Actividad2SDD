using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Tutor)] public sealed class AcuerdosController(ITutoriasService service) : Controller { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); [HttpGet] public IActionResult Create(Guid tutoriaId) { ViewBag.TutoriaId = tutoriaId; return View(); } [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Guid tutoriaId, CrearAcuerdo request, CancellationToken ct) { await service.CrearAcuerdoAsync(tutoriaId, UserId, request, ct); TempData["Success"] = "Acuerdo creado."; return RedirectToAction("Index", "Agenda"); } }
