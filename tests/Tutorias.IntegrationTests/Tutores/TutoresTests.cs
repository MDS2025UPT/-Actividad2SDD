using System.Net;
namespace Tutorias.IntegrationTests.Tutores;
public sealed class TutoresTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Tutor_endpoint_requires_administrator() { var response = await factory.CreateClient().PostAsync("/api/v1/tutores", null); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
