using Microsoft.AspNetCore.Identity;
namespace Tutorias.Infrastructure.Identity;
public sealed class ApplicationUser : IdentityUser<Guid> { public string Nombre { get; set; } = ""; public string Apellidos { get; set; } = ""; public bool Activo { get; set; } = true; public DateTimeOffset FechaRegistroUtc { get; set; } = DateTimeOffset.UtcNow; }
