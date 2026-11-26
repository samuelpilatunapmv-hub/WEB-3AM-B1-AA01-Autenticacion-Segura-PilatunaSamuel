using AutenticacionSeguraAA01.Models;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSeguraAA01.Negocio
{
    public class AuthServicio
    {
        private readonly UserManager<UsuarioApp> _userManager;
        private readonly SignInManager<UsuarioApp> _signInManager;
        private readonly IEmailService _emailService;

        public AuthServicio(
            UserManager<UsuarioApp> userManager,
            SignInManager<UsuarioApp> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<(bool Exito, string Error)> RegistrarClienteAsync(RegistroViewModel modelo)
        {
            var existente = await _userManager.FindByEmailAsync(modelo.Email);
            if (existente != null)
            {
                return (false, "Ya existe una cuenta registrada con ese correo electrónico.");
            }

            var usuario = new UsuarioApp
            {
                UserName = modelo.Email,
                Email = modelo.Email,
                NombreCompleto = modelo.NombreCompleto.Trim(),
                Activo = true
            };

            var resultado = await _userManager.CreateAsync(usuario, modelo.Password);
            if (!resultado.Succeeded)
            {
                string errores = string.Join(" ", resultado.Errors.Select(e => e.Description));
                return (false, errores);
            }

            // Todo usuario registrado públicamente recibe siempre el rol Cliente
            await _userManager.AddToRoleAsync(usuario, "Cliente");
            return (true, string.Empty);
        }

        public async Task<(bool Exito, string Mensaje)> IniciarSesionAsync(LoginViewModel modelo)
        {
            var usuario = await _userManager.FindByEmailAsync(modelo.Email);
            if (usuario == null)
            {
                return (false, "Correo electrónico o contraseña incorrectos.");
            }

            if (!usuario.Activo)
            {
                return (false, "Su cuenta se encuentra deshabilitada. Contacte al administrador.");
            }

            bool esAdmin = string.Equals(usuario.Email, "admin.taller@prueba.local", StringComparison.OrdinalIgnoreCase);
            var resultado = await _signInManager.PasswordSignInAsync(
                usuario.UserName!,
                modelo.Password,
                isPersistent: modelo.Recordarme,
                lockoutOnFailure: !esAdmin);

            if (resultado.Succeeded)
            {
                return (true, string.Empty);
            }

            if (resultado.IsLockedOut)
            {
                return (false, "La cuenta está bloqueada temporalmente por varios intentos fallidos. Intente más tarde.");
            }

            return (false, "Correo electrónico o contraseña incorrectos.");
        }

        public async Task CerrarSesionAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task SolicitarRecuperacionPasswordAsync(string email, Func<string, string, string> crearEnlace)
        {
            var usuario = await _userManager.FindByEmailAsync(email);
            if (usuario == null || !usuario.Activo)
            {
                // No revelamos si el correo existe o no por seguridad
                return;
            }

            string token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            string enlace = crearEnlace(usuario.Email!, token);

            string cuerpo = $@"
                <p>Hola <strong>{usuario.NombreCompleto}</strong>,</p>
                <p>Recibimos una solicitud para restablecer la contraseña de tu cuenta.</p>
                <p>Haz clic en el siguiente enlace para crear una nueva contraseña (este enlace vence y solo puede usarse una vez):</p>
                <p><a href=""{enlace}"">Restablecer contraseña</a></p>
                <p>Si tú no solicitaste este cambio, puedes ignorar este mensaje.</p>";

            await _emailService.EnviarCorreoAsync(
                usuario.Email!,
                "Recuperación de contraseña - Taller Automotriz",
                cuerpo);
        }

        public async Task<(bool Exito, string Error)> RestablecerPasswordAsync(RestablecerPasswordViewModel modelo)
        {
            var usuario = await _userManager.FindByEmailAsync(modelo.Email);
            if (usuario == null)
            {
                return (false, "No fue posible validar la solicitud de restablecimiento.");
            }

            var resultado = await _userManager.ResetPasswordAsync(usuario, modelo.Token, modelo.NuevaPassword);
            if (!resultado.Succeeded)
            {
                return (false, "El enlace de recuperación no es válido, ya fue utilizado o ha expirado.");
            }

            // Actualiza el sello de seguridad para invalidar sesiones anteriores
            await _userManager.UpdateSecurityStampAsync(usuario);
            return (true, string.Empty);
        }

        public async Task<(bool Exito, string Error)> CambiarPasswordAsync(string userId, string passwordActual, string nuevaPassword)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                return (false, "Usuario no encontrado.");
            }

            var resultado = await _userManager.ChangePasswordAsync(usuario, passwordActual, nuevaPassword);
            if (!resultado.Succeeded)
            {
                return (false, "No se pudo cambiar la contraseña. Verifique que su contraseña actual sea correcta y que la nueva cumpla con los requisitos.");
            }

            await _signInManager.RefreshSignInAsync(usuario);
            return (true, string.Empty);
        }
    }
}