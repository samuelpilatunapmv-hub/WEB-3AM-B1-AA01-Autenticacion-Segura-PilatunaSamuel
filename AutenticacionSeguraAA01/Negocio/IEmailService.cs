namespace AutenticacionSeguraAA01.Negocio
{
    public interface IEmailService
    {
        Task EnviarCorreoAsync(string paraEmail, string asunto, string cuerpoHtml);
    }
}