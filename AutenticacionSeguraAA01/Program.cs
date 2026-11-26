using AutenticacionSeguraAA01.Datos;
using AutenticacionSeguraAA01.Models;
using AutenticacionSeguraAA01.Negocio;
using AutenticacionSeguraAA01.Servicios;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Conexión a SQL Server y DbContext
var cadenaConexion = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(cadenaConexion));

// 2. Configuración de ASP.NET Core Identity (hash PBKDF2 por defecto, bloqueo temporal y tokens)
builder.Services.AddIdentity<UsuarioApp, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.User.RequireUniqueEmail = true;

    // Bloqueo temporal por intentos fallidos
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 4;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Vigencia de tokens de recuperación de contraseña (ej. 1 hora)
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromHours(1);
});

// 3. Configuración de cookies de autenticación seguras
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/Login";
    options.LogoutPath = "/Cuenta/Logout";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});

// 4. Registro de servicios de Negocio e Infraestructura de correo
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<AuthServicio>();
builder.Services.AddScoped<UsuarioAdminServicio>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Sembrar roles y administrador inicial al arrancar
using (var scope = app.Services.CreateScope())
{
    await SeedDatos.InicializarAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();