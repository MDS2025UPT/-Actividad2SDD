using System.Net;
namespace Tutorias.IntegrationTests.Estudiantes;
public sealed class EstudiantesTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Student_endpoint_requires_administrator() { var response = await factory.CreateClient().PostAsync("/api/v1/estudiantes", null); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
