using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
using Tutorias.Domain.Enums;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Estudiante)] public sealed class HistorialController(ITutoriasService service) : Controller { public async Task<IActionResult> Index(int page = 1, EstadoCita? estado = null, CancellationToken ct = default) => View(await service.HistorialAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), page, 20, estado, ct)); }
