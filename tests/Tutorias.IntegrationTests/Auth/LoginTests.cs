using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tutorias.Infrastructure.Identity;
namespace Tutorias.IntegrationTests.Auth;
public sealed class LoginTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    [Fact] public async Task Active_user_can_login_and_inactive_user_cannot()
    {
        using var scope = factory.Services.CreateScope(); var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var active = new ApplicationUser { UserName = "active@uni.edu", Email = "active@uni.edu", Nombre = "Activo", Apellidos = "Usuario" }; Assert.True((await users.CreateAsync(active, "Prueba123!")).Succeeded);
        var inactive = new ApplicationUser { UserName = "inactive@uni.edu", Email = "inactive@uni.edu", Nombre = "Inactivo", Apellidos = "Usuario", Activo = false }; Assert.True((await users.CreateAsync(inactive, "Prueba123!")).Succeeded);
        var client = factory.CreateClient(); var ok = await client.PostAsJsonAsync("/api/v1/auth/login", new { correo = active.Email, contrasena = "Prueba123!" }); var denied = await client.PostAsJsonAsync("/api/v1/auth/login", new { correo = inactive.Email, contrasena = "Prueba123!" });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode); Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
    }
}
