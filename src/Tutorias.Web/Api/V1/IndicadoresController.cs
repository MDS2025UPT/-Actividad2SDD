using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/indicadores"), Authorize(Roles = Roles.Coordinador + "," + Roles.Administrador)] public sealed class IndicadoresController(ITutoriasService service) : ControllerBase { [HttpGet] public Task<Indicadores> Get(Guid periodoId, Guid? programaId, CancellationToken ct) => service.IndicadoresAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), periodoId, programaId, ct); }
