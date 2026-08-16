using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Infrastructure.Identity;
namespace Tutorias.Web.Api.V1;
[ApiController, Route("api/v1/auth")]
public sealed class AuthController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users) : ControllerBase
{
    [HttpPost("login")] public async Task<IActionResult> Login(LoginRequest request) { var user = await users.FindByEmailAsync(request.Correo); if (user is null || !user.Activo) return Unauthorized(Problem(title: "Correo o contrasena incorrectos.")); var result = await signIn.PasswordSignInAsync(user, request.Contrasena, false, true); return result.Succeeded ? Ok(new { message = "Sesion iniciada" }) : Unauthorized(Problem(title: "Correo o contrasena incorrectos.")); }
    [HttpPost("logout")] public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return NoContent(); }
    [HttpPost("change-password")] public async Task<IActionResult> ChangePassword(ChangePasswordRequest request) { var user = await users.GetUserAsync(User); if (user is null) return Unauthorized(); var result = await users.ChangePasswordAsync(user, request.Actual, request.Nueva); return result.Succeeded ? NoContent() : UnprocessableEntity(Problem(title: "No fue posible cambiar la contrasena.")); }
    public sealed record LoginRequest(string Correo, string Contrasena); public sealed record ChangePasswordRequest(string Actual, string Nueva);
}
