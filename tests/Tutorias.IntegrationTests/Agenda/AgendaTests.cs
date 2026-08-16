using System.Net;
namespace Tutorias.IntegrationTests.Agenda;
public sealed class AgendaTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Agenda_requires_tutor() { var response = await factory.CreateClient().GetAsync("/api/v1/citas/agenda"); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
