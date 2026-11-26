using AutenticacionSeguraAA01.Models;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSeguraAA01.Datos
{
    public static class SeedDatos
    {
        public static async Task InicializarAsync(IServiceProvider servicios)
        {
            var roleManager = servicios.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = servicios.GetRequiredService<UserManager<UsuarioApp>>();

            string[] roles = { "Administrador", "Cliente" };

            foreach (var rol in roles)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            string correoAdmin = "admin.taller@prueba.local";
            var adminUsuario = await userManager.FindByEmailAsync(correoAdmin);

            if (adminUsuario == null)
            {
                adminUsuario = new UsuarioApp
                {
                    UserName = correoAdmin,
                    Email = correoAdmin,
                    EmailConfirmed = true,
                    NombreCompleto = "Administrador Inicial Taller",
                    Activo = true,
                    LockoutEnabled = false  
                };

                var resultado = await userManager.CreateAsync(adminUsuario, "Admin123!");
                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUsuario, "Administrador");
                }
            }
        }
    }
}