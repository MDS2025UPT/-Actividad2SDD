using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
using Tutorias.Domain.Enums;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/citas"), Authorize]
public sealed class CitasController(ITutoriasService service) : ControllerBase {
 Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 [HttpPost, Authorize(Roles = Roles.Estudiante)] public async Task<IActionResult> Post(CrearCita r, CancellationToken ct) { var c = await service.SolicitarCitaAsync(UserId, r, ct); return Created($"/api/v1/citas/{c.Id}", c); }
 [HttpPost("{id:guid}/confirmacion"), Authorize(Roles = Roles.Tutor)] public async Task<CitaResult> Confirmar(Guid id, CancellationToken ct) { var c = await service.ConfirmarAsync(id, UserId, ct); return new(c.Id, c.Folio, c.Estado); }
 [HttpPost("{id:guid}/cancelacion")] public async Task<CitaResult> Cancelar(Guid id, [FromBody] CancelarRequest r, CancellationToken ct) { var student = User.IsInRole(Roles.Estudiante); var c = await service.CancelarAsync(id, UserId, student, r.Motivo, ct); return new(c.Id, c.Folio, c.Estado); }
 [HttpPost("{id:guid}/tutoria"), Authorize(Roles = Roles.Tutor)] public async Task<IActionResult> Tutoria(Guid id, CrearTutoria r, CancellationToken ct) => Created("", await service.RegistrarTutoriaAsync(id, UserId, r, ct));
 [HttpPost("{id:guid}/asistencia"), Authorize(Roles = Roles.Tutor)] public async Task<IActionResult> Asistencia(Guid id, CancellationToken ct) { await service.RegistrarAsistenciaAsync(id, UserId, false, ct); return NoContent(); }
 [HttpPost("{id:guid}/inasistencia"), Authorize(Roles = Roles.Tutor)] public async Task<IActionResult> Inasistencia(Guid id, CancellationToken ct) { await service.RegistrarAsistenciaAsync(id, UserId, true, ct); return NoContent(); }
 [HttpGet("agenda"), Authorize(Roles = Roles.Tutor)] public Task<Paged<Tutorias.Domain.Entities.Cita>> Agenda(int page = 1, int pageSize = 20, DateOnly? fecha = null, EstadoCita? estado = null, CancellationToken ct = default) => service.AgendaAsync(UserId, page, pageSize, fecha, estado, ct);
 public sealed record CancelarRequest(string? Motivo); public sealed record CitaResult(Guid Id, string Folio, EstadoCita Estado);
}
