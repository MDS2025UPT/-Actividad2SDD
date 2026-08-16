using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/acuerdos"), Authorize(Roles = Roles.Tutor)] public sealed class AcuerdosController(ITutoriasService service) : ControllerBase { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); [HttpPost("tutorias/{tutoriaId:guid}")] public async Task<IActionResult> Post(Guid tutoriaId, CrearAcuerdo request, CancellationToken ct) => Created("", await service.CrearAcuerdoAsync(tutoriaId, UserId, request, ct)); [HttpPut("{id:guid}")] public Task<Tutorias.Domain.Entities.Acuerdo> Put(Guid id, ActualizarAcuerdo request, CancellationToken ct) => service.ActualizarAcuerdoAsync(id, UserId, request, ct); }
