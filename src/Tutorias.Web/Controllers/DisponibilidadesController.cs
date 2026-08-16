using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Tutor)] public sealed class DisponibilidadesController(ITutoriasService service) : Controller { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); public async Task<IActionResult> Index(CancellationToken ct) => View(await service.DisponibilidadesPropiasAsync(UserId, ct)); [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(CrearDisponibilidad request, CancellationToken ct) { await service.CrearDisponibilidadPropiaAsync(UserId, request, ct); return RedirectToAction(nameof(Index)); } [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Estado(Guid id, bool activa, CancellationToken ct) { await service.CambiarEstadoDisponibilidadAsync(id, UserId, activa, ct); return RedirectToAction(nameof(Index)); } }
