using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Infrastructure;
using Tutorias.Application;
using Tutorias.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Tutorias.Infrastructure.Persistence;
using Tutorias.Web.Filters;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options => options.Filters.Add<FormExceptionFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthorization();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) { if (app.Environment.IsEnvironment("Testing")) await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync(); var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>(); foreach (var role in new[] { Roles.Administrador, Roles.Estudiante, Roles.Tutor, Roles.Coordinador }) if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole<Guid>(role)); }
app.UseExceptionHandler(error => error.Run(async context => { var feature = context.Features.Get<IExceptionHandlerFeature>(); app.Logger.LogError(feature?.Error, "Error no controlado. TraceId: {TraceId}", context.TraceIdentifier); var (status, title) = feature?.Error switch { UnauthorizedAccessException => (403, "No tienes permiso para realizar esta accion."), Tutorias.Domain.Entities.DomainException domain => (422, domain.Message), _ => (500, "Ocurrio un error inesperado.") }; await Results.Problem(statusCode: status, title: title, extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier }).ExecuteAsync(context); }));
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();
app.Run();
public partial class Program { }
