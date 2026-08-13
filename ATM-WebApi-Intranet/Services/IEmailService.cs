using ATM_WebApi_Intranet.Controllers;
using static ATM_WebApi_Intranet.Controllers.FallasUnidadesController;
using static ATM_WebApi_Intranet.Services.EmailService;

namespace ATM_WebApi_Intranet.Services
{
    public interface IEmailService
    {
        /// <summary>
        /// Envía un correo electrónico básico
        /// </summary>
        Task<bool> SendEmailAsync(string to, string subject, string body, List<AttachmentDto>? attachments = null);

        /// <summary>
        /// Envía una notificación de ingreso con imágenes incrustadas
        /// </summary>
        Task<bool> SendIngresoNotificationWithImagesAsync(
            int idMovimiento,
            string estatus,
            string usuario,
            List<EquipoInfo> equipos,
            List<FallaConImagen> fallas
        );

        /// <summary>
        /// Envía una notificación de validación de Tráfico (Revisión de Golpes)
        /// </summary>
        Task<bool> SendValidacionTraficoNotificationAsync(ValidacionTraficoEmailDTO data);

    }

    public class AttachmentDto
    {
        public string? FileName { get; set; }
        public byte[]? Content { get; set; }
        public string? ContentType { get; set; }
    }
}