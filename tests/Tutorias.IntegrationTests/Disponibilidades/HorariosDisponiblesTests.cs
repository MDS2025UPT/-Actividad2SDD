using System.Net;
namespace Tutorias.IntegrationTests.Disponibilidades;
public sealed class HorariosDisponiblesTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Available_schedule_endpoint_requires_student() { var response = await factory.CreateClient().GetAsync($"/api/v1/tutores/{Guid.NewGuid()}/horarios-disponibles?fecha=2030-01-01"); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
