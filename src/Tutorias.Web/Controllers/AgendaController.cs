using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
using Tutorias.Domain.Enums;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Tutor)] public sealed class AgendaController(ITutoriasService service) : Controller { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); public async Task<IActionResult> Index(int page = 1, DateOnly? fecha = null, EstadoCita? estado = null, CancellationToken ct = default) => View(await service.AgendaAsync(UserId, page, 20, fecha, estado, ct)); [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Confirmar(Guid id, CancellationToken ct) { await service.ConfirmarAsync(id, UserId, ct); return RedirectToAction(nameof(Index)); } [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Asistencia(Guid id, bool inasistencia, CancellationToken ct) { await service.RegistrarAsistenciaAsync(id, UserId, inasistencia, ct); return RedirectToAction(nameof(Index)); } }
