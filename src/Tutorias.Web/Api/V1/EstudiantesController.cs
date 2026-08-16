using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Application;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/estudiantes"), Authorize(Roles = Roles.Administrador)] public sealed class EstudiantesController(ITutoriasService service) : ControllerBase { [HttpPost] public async Task<IActionResult> Post(CrearEstudiante request, CancellationToken ct) { var e = await service.CrearEstudianteAsync(request, ct); return Created($"/api/v1/estudiantes/{e.Id}", e); } }
