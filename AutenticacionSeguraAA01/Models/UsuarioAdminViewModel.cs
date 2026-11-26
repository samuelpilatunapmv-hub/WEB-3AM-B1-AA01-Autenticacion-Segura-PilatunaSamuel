using System.ComponentModel.DataAnnotations;

namespace AutenticacionSeguraAA01.Models
{
    public class UsuarioAdminViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un rol.")]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Cliente";

        [Display(Name = "Cuenta activa")]
        public bool Activo { get; set; } = true;
    }
}