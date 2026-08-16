using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tutorias.Application;
using Tutorias.Infrastructure.Identity;
using Tutorias.Infrastructure.Persistence;
namespace Tutorias.Infrastructure;
public static class DependencyInjection { public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration c) { services.AddHttpContextAccessor(); services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(c.GetConnectionString("DefaultConnection"))); services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(o => { o.Lockout.MaxFailedAccessAttempts = 5; o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); o.SignIn.RequireConfirmedAccount = false; o.Password.RequiredLength = 6; o.Password.RequireDigit = true; o.Password.RequireLowercase = true; o.Password.RequireUppercase = true; o.Password.RequireNonAlphanumeric = false; o.Password.RequiredUniqueChars = 1; }).AddEntityFrameworkStores<ApplicationDbContext>(); services.ConfigureApplicationCookie(o => { o.Cookie.HttpOnly = true; o.Cookie.SameSite = SameSiteMode.Lax; o.LoginPath = "/Account/Login"; o.Events.OnValidatePrincipal = async context => { var manager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>(); var user = await manager.GetUserAsync(context.Principal); if (user is null || !user.Activo) context.RejectPrincipal(); }; }); services.AddScoped<TutoriasService>(); services.AddScoped<ITutoriasService>(provider => provider.GetRequiredService<TutoriasService>()); services.AddScoped<ITutoresConsulta>(provider => provider.GetRequiredService<TutoriasService>()); services.AddScoped<IPeriodosConsulta>(provider => provider.GetRequiredService<TutoriasService>()); return services; } }
