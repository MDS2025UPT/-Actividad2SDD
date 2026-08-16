using System.Net;
namespace Tutorias.IntegrationTests.Indicadores;
public sealed class IndicadoresTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Indicators_require_coordinator() { var response = await factory.CreateClient().GetAsync($"/api/v1/indicadores?periodoId={Guid.NewGuid()}"); Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode); } }
