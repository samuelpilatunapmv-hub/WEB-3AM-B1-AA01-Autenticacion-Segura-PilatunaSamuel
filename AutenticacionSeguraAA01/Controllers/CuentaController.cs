using System.Security.Claims;
using AutenticacionSeguraAA01.Models;
using AutenticacionSeguraAA01.Negocio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSeguraAA01.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AuthServicio _authServicio;
        private readonly UserManager<UsuarioApp> _userManager;

        public CuentaController(AuthServicio authServicio, UserManager<UsuarioApp> userManager)
        {
            _authServicio = authServicio;
            _userManager = userManager;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var (exito, error) = await _authServicio.RegistrarClienteAsync(modelo);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["MensajeExito"] = "Cuenta registrada correctamente con el rol Cliente. Ahora puede iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var (exito, mensaje) = await _authServicio.IniciarSesionAsync(modelo);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, mensaje);
                return View(modelo);
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Perfil));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authServicio.CerrarSesionAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult OlvidePassword()
        {
            return View(new OlvidePasswordViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OlvidePassword(OlvidePasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                await _authServicio.SolicitarRecuperacionPasswordAsync(modelo.Email, (email, token) =>
                {
                    return Url.Action(
                        action: nameof(RestablecerPassword),
                        controller: "Cuenta",
                        values: new { email, token },
                        protocol: Request.Scheme) ?? string.Empty;
                });

                ViewBag.CorreoEnviado = true;
                return View(new OlvidePasswordViewModel());
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty,
                    "No se pudo enviar el correo de recuperación. Revise la configuración SMTP y User Secrets.");
                return View(modelo);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult RestablecerPassword(string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                ModelState.AddModelError(string.Empty, "Enlace de recuperación incompleto o no válido.");
            }

            return View(new RestablecerPasswordViewModel
            {
                Email = email ?? string.Empty,
                Token = token ?? string.Empty
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestablecerPassword(RestablecerPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var (exito, error) = await _authServicio.RestablecerPasswordAsync(modelo);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["MensajeExito"] = "Su contraseña ha sido restablecida correctamente. Ya puede iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            return View(new PerfilViewModel
            {
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Rol = roles.FirstOrDefault() ?? "Cliente"
            });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(PerfilViewModel modelo)
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            modelo.NombreCompleto = usuario.NombreCompleto;
            modelo.Email = usuario.Email ?? string.Empty;
            modelo.Rol = roles.FirstOrDefault() ?? "Cliente";

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return RedirectToAction(nameof(Login));
            }

            var (exito, error) = await _authServicio.CambiarPasswordAsync(
                userId,
                modelo.PasswordActual,
                modelo.NuevaPassword);

            if (!exito)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["MensajeExito"] = "Contraseña actualizada correctamente.";
            return RedirectToAction(nameof(Perfil));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}