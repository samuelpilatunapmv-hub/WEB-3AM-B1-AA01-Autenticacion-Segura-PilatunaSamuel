using AutenticacionSeguraAA01.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSeguraAA01.Datos
{
    public class ApplicationDbContext : IdentityDbContext<UsuarioApp>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}