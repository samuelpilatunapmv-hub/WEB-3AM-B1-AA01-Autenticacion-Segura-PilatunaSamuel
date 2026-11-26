using Microsoft.AspNetCore.Identity;

namespace AutenticacionSeguraAA01.Models
{
    public class UsuarioApp : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}