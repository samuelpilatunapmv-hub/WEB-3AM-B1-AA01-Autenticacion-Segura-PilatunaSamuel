using System.Net;
using System.Net.Mail;
using AutenticacionSeguraAA01.Negocio;

namespace AutenticacionSeguraAA01.Servicios
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _configuracion;

        public SmtpEmailService(IConfiguration configuracion)
        {
            _configuracion = configuracion;
        }

        public async Task EnviarCorreoAsync(string paraEmail, string asunto, string cuerpoHtml)
        {
            string? host = _configuracion["EmailSettings:Host"];
            string? puertoTexto = _configuracion["EmailSettings:Port"];
            string? enableSslTexto = _configuracion["EmailSettings:EnableSsl"];
            string? fromEmail = _configuracion["EmailSettings:FromEmail"];
            string? fromName = _configuracion["EmailSettings:FromName"] ?? "Sistema Taller";
            string? usuario = _configuracion["EmailSettings:Username"] ?? fromEmail;
            string? password = _configuracion["EmailSettings:Password"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(puertoTexto) ||
                string.IsNullOrWhiteSpace(fromEmail) ||
                string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Falta configurar los parámetros de correo o la contraseña SMTP en User Secrets o variables de entorno.");
            }

            int puerto = int.Parse(puertoTexto);
            bool enableSsl = bool.TryParse(enableSslTexto, out bool ssl) ? ssl : true;

            using var cliente = new SmtpClient(host, puerto)
            {
                EnableSsl = enableSsl,
                Credentials = new NetworkCredential(usuario, password)
            };

            using var mensaje = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName),
                Subject = asunto,
                Body = cuerpoHtml,
                IsBodyHtml = true
            };

            mensaje.To.Add(paraEmail);

            await cliente.SendMailAsync(mensaje);
        }
    }
}