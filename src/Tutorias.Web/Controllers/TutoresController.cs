using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Administrador)] public sealed class TutoresController(ITutoriasService service) : Controller { [HttpGet] public IActionResult Create() => View(); [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(CrearTutor request, string confirmacionContrasena, CancellationToken ct) { if (request.Contrasena != confirmacionContrasena) ModelState.AddModelError("", "La confirmacion de contrasena no coincide."); if (!ModelState.IsValid) return View(request); await service.CrearTutorAsync(request, ct); TempData["Success"] = "Tutor registrado."; return RedirectToAction(nameof(Create)); } }
