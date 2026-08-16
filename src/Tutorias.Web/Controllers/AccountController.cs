using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tutorias.Infrastructure.Identity;
namespace Tutorias.Web.Controllers;
public sealed class AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users) : Controller {
 [HttpGet] public IActionResult Login() => View();
 [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Login(string correo, string contrasena, string? returnUrl) { var user = await users.FindByEmailAsync(correo); if (user is null || !user.Activo || !await users.CheckPasswordAsync(user, contrasena)) { ModelState.AddModelError("", "Correo o contrasena incorrectos."); return View(); } var result = await signIn.PasswordSignInAsync(user, contrasena, false, true); if (!result.Succeeded) { ModelState.AddModelError("", "No fue posible completar la operacion con esta cuenta."); return View(); } return LocalRedirect(returnUrl ?? "/"); }
 [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction(nameof(Login)); }
 [HttpGet] public IActionResult ChangePassword() => View();
 [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> ChangePassword(string actual, string nueva, string confirmacion) { if (nueva != confirmacion) { ModelState.AddModelError("", "La confirmacion no coincide."); return View(); } var user = await users.GetUserAsync(User); if (user is null) return Challenge(); var result = await users.ChangePasswordAsync(user, actual, nueva); if (!result.Succeeded) { ModelState.AddModelError("", "No fue posible cambiar la contrasena."); return View(); } await signIn.RefreshSignInAsync(user); TempData["Success"] = "Contrasena actualizada."; return RedirectToAction("Index", "Home"); }
}
