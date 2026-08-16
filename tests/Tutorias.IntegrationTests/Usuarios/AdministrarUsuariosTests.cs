using System.Net;
namespace Tutorias.IntegrationTests.Usuarios;
public sealed class AdministrarUsuariosTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Users_endpoint_requires_administrator() { var response = await factory.CreateClient().GetAsync("/api/v1/usuarios"); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
