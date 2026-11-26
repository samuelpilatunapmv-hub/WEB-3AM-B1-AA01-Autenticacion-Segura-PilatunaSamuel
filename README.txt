# Autenticación Segura — WEB-3AM-B1-AA01

Proyecto en .NET / ASP.NET Core MVC con inicio de sesión, control de roles, protección de la cuenta principal del administrador, desbloqueo manual de usuarios bloqueados y respaldo de la base de datos en SQL Server.

## Base de datos y conexión en Visual Studio

- **Servidor SQL Server:** `LAPTOP-C35025B8`
- **Base de datos:** `AutenticacionSeguraAA01DB`
- **Cadena de conexión (`appsettings.json`):**
  ```text
  Server=LAPTOP-C35025B8;Database=AutenticacionSeguraAA01DB;Trusted_Connection=True;TrustServerCertificate=True;

Script SQL de tablas: guardado en la carpeta SQL server/BaseDatos_AutenticacionSeguraAA01.sql.

Cuentas de acceso (pruebas)
Administrador principal:

Correo / Usuario: admin.taller@prueba.local

Contraseña: admin123

Cliente de prueba:

Correo / Usuario: Samuel.pilatunapmv@gmail.com

Contraseña: 11pepe123

Estructura de carpetas y archivos (Visual Studio)
Plaintext
AutenticacionSeguraAA01/
├── Controllers/
│   ├── AdminUsuariosController.cs
│   └── CuentaController.cs
├── Datos/
├── Migrations/
├── Models/
├── Negocio/
├── Properties/
├── Servicios/
│   ├── AuthServicio.cs
│   └── UsuarioAdminServicio.cs
├── SQL server/
│   └── BaseDatos_AutenticacionSeguraAA01.sql
├── Views/
│   ├── AdminUsuarios/
│   │   ├── Editar.cshtml
│   │   └── Index.cshtml
│   ├── Cuenta/
│   ├── Home/
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _ValidationScriptsPartial.cshtml
│       ├── _ViewImports.cshtml
│       └── _ViewStart.cshtml
├── wwwroot/
├── appsettings.json
├── Program.cs
├── .gitignore
└── README.md

Funcionalidades principales
Protección de la cuenta principal del administrador para evitar que se bloquee o se deshabilite por accidente.

Acción y botón Desbloquear en la gestión de usuarios para habilitar nuevamente a cuentas bloqueadas por intentos fallidos.

Script de base de datos en SQL Server para consultar o recrear las tablas del sistema.