using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/usuarios"), Authorize(Roles = Roles.Administrador)] public sealed class UsuariosController(ITutoriasService service) : ControllerBase { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); [HttpGet] public Task<IReadOnlyList<UsuarioItem>> Get(CancellationToken ct) => service.UsuariosAsync(ct); [HttpPatch("{id:guid}/estado")] public async Task<IActionResult> Estado(Guid id, ActualizarEstadoUsuarioRequest r, CancellationToken ct) { await service.CambiarEstadoUsuarioAsync(UserId, id, r.Activa, ct); return NoContent(); } public sealed record ActualizarEstadoUsuarioRequest(bool Activa); }
