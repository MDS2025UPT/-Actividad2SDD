using System.Net;
namespace Tutorias.IntegrationTests.Historial;
public sealed class HistorialTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task History_requires_student() { var response = await factory.CreateClient().GetAsync("/api/v1/historial"); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
