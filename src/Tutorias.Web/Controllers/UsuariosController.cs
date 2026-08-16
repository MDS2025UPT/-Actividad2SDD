using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Controllers;
[Authorize(Roles = Roles.Administrador)] public sealed class UsuariosController(ITutoriasService service) : Controller { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); public async Task<IActionResult> Index(CancellationToken ct) => View(await service.UsuariosAsync(ct)); [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Estado(Guid id, bool activo, CancellationToken ct) { await service.CambiarEstadoUsuarioAsync(UserId, id, activo, ct); return RedirectToAction(nameof(Index)); } }
