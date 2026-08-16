using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tutorias.Infrastructure.Persistence;
namespace Tutorias.IntegrationTests;
public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program> { readonly string database = Path.Combine(Path.GetTempPath(), $"tutorias-{Guid.NewGuid():N}.db"); protected override void ConfigureWebHost(IWebHostBuilder builder) { builder.UseEnvironment("Testing"); builder.ConfigureServices(services => { services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>)); services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={database}")); }); } protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing && File.Exists(database)) File.Delete(database); } }
