using AutenticacionSeguraAA01.Models;
using AutenticacionSeguraAA01.Negocio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSeguraAA01.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminUsuariosController : Controller
    {
        private readonly UsuarioAdminServicio _usuarioAdminServicio;

        public AdminUsuariosController(UsuarioAdminServicio usuarioAdminServicio)
        {
            _usuarioAdminServicio = usuarioAdminServicio;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioAdminServicio.ListarUsuariosAsync();
            return View(usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var modelo = await _usuarioAdminServicio.ObtenerPorIdAsync(id);
            if (modelo == null)
            {
                return NotFound();
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(UsuarioAdminViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var (exito, error) = await _usuarioAdminServicio.ActualizarUsuarioAsync(modelo);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["MensajeExito"] = "Usuario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desbloquear(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var (exito, error) = await _usuarioAdminServicio.DesbloquearUsuarioAsync(id);
            if (!exito)
            {
                TempData["MensajeError"] = error;
            }
            else
            {
                TempData["MensajeExito"] = "Usuario desbloqueado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

}