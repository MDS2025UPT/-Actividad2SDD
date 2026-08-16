namespace Tutorias.IntegrationTests;
public sealed class SmokeTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory> { [Fact] public async Task Home_page_is_available() { var response = await factory.CreateClient().GetAsync("/"); response.EnsureSuccessStatusCode(); } }
