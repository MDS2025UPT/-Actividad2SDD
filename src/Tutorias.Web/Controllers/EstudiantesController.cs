using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Administrador)] public sealed class EstudiantesController(ITutoriasService service) : Controller { [HttpGet] public IActionResult Create() => View(); [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(CrearEstudiante request, string confirmacionContrasena, CancellationToken ct) { if (request.Contrasena != confirmacionContrasena) ModelState.AddModelError("", "La confirmacion de contrasena no coincide."); if (!ModelState.IsValid) return View(request); await service.CrearEstudianteAsync(request, ct); TempData["Success"] = "Estudiante registrado."; return RedirectToAction(nameof(Create)); } }
