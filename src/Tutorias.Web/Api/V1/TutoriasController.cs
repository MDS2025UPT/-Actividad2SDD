using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/tutorias"), Authorize(Roles = Roles.Tutor)] public sealed class TutoriasController(ITutoriasService service) : ControllerBase { Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); [HttpPost("citas/{citaId:guid}")] public async Task<IActionResult> Post(Guid citaId, CrearTutoria request, CancellationToken ct) => Created("", await service.RegistrarTutoriaAsync(citaId, UserId, request, ct)); }
