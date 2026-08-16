using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
using Tutorias.Domain.Enums;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/historial"), Authorize(Roles = Roles.Estudiante)] public sealed class HistorialController(ITutoriasService service) : ControllerBase { [HttpGet] public Task<Paged<HistorialItem>> Get(int page = 1, int pageSize = 20, EstadoCita? estado = null, CancellationToken ct = default) => service.HistorialAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), page, pageSize, estado, ct); }
