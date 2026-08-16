using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Coordinador + "," + Roles.Administrador)] public sealed class IndicadoresController(ITutoriasService service) : Controller { public async Task<IActionResult> Index(Guid periodoId, Guid? programaId, CancellationToken ct) => View(await service.IndicadoresAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), periodoId, programaId, ct)); }
