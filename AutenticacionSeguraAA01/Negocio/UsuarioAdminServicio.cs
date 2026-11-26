using AutenticacionSeguraAA01.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSeguraAA01.Negocio
{
    public class UsuarioAdminServicio
    {
        private readonly UserManager<UsuarioApp> _userManager;

        public UsuarioAdminServicio(UserManager<UsuarioApp> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<UsuarioAdminViewModel>> ListarUsuariosAsync()
        {
            var usuarios = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var lista = new List<UsuarioAdminViewModel>();

            foreach (var u in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(u);
                lista.Add(new UsuarioAdminViewModel
                {
                    Id = u.Id,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email ?? string.Empty,
                    Rol = roles.FirstOrDefault() ?? "Cliente",
                    Activo = u.Activo
                });
            }

            return lista;
        }

        public async Task<UsuarioAdminViewModel?> ObtenerPorIdAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            return new UsuarioAdminViewModel
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Rol = roles.FirstOrDefault() ?? "Cliente",
                Activo = usuario.Activo
            };
        }

        public async Task<(bool Exito, string Error)> ActualizarUsuarioAsync(UsuarioAdminViewModel modelo)
        {
            if (modelo.Rol != "Cliente" && modelo.Rol != "Administrador")
            {
                return (false, "Rol no válido.");
            }

            var usuario = await _userManager.FindByIdAsync(modelo.Id);
            if (usuario == null)
            {
                return (false, "Usuario no encontrado.");
            }

            bool esAdminPrincipal = string.Equals(usuario.Email, "admin.taller@prueba.local", StringComparison.OrdinalIgnoreCase);
            if (esAdminPrincipal && !modelo.Activo)
            {
                return (false, "No se puede deshabilitar la cuenta principal del administrador.");
            }

            var rolesActuales = await _userManager.GetRolesAsync(usuario);
            bool eraAdminActivo = rolesActuales.Contains("Administrador") && usuario.Activo;
            bool seguiraSiendoAdminActivo = (modelo.Rol == "Administrador") && modelo.Activo;

            if (eraAdminActivo && !seguiraSiendoAdminActivo)
            {
                var todosAdmins = await _userManager.GetUsersInRoleAsync("Administrador");
                int adminsActivos = todosAdmins.Count(a => a.Activo);

                if (adminsActivos <= 1)
                {
                    return (false, "No se puede deshabilitar ni quitar el rol al último administrador activo del sistema.");
                }
            }

            usuario.Activo = modelo.Activo;
            var actualizarUsuario = await _userManager.UpdateAsync(usuario);
            if (!actualizarUsuario.Succeeded)
            {
                return (false, "No se pudo actualizar el estado de la cuenta.");
            }

            if (!rolesActuales.Contains(modelo.Rol))
            {
                if (rolesActuales.Count > 0)
                {
                    await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
                }
                await _userManager.AddToRoleAsync(usuario, modelo.Rol);
            }


            return (true, string.Empty);

        }
        public async Task<(bool Exito, string Error)> DesbloquearUsuarioAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                return (false, "Usuario no encontrado.");
            }

            var limpiarBloqueo = await _userManager.SetLockoutEndDateAsync(usuario, null);
            if (!limpiarBloqueo.Succeeded)
            {
                return (false, "No se pudo quitar el bloqueo de la cuenta.");
            }

            var reiniciarIntentos = await _userManager.ResetAccessFailedCountAsync(usuario);
            if (!reiniciarIntentos.Succeeded)
            {
                return (false, "No se pudo reiniciar el contador de intentos fallidos.");
            }

            return (true, string.Empty);
        }
    }
}