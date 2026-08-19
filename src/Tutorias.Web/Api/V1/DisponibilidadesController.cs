using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/disponibilidades"), Authorize(Roles = Roles.Tutor)]
public sealed class DisponibilidadesController(ITutoriasService service) : ControllerBase { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); [HttpGet] public Task<IReadOnlyList<Tutorias.Domain.Entities.Disponibilidad>> Get(CancellationToken ct) => service.DisponibilidadesPropiasAsync(UserId, ct); [HttpPatch("{id:guid}/estado")] public async Task<IActionResult> Estado(Guid id, [FromBody] ActualizarEstadoDisponibilidadRequest request, CancellationToken ct) { await service.CambiarEstadoDisponibilidadAsync(id, UserId, request.Activa, ct); return NoContent(); } public sealed record ActualizarEstadoDisponibilidadRequest(bool Activa); }
