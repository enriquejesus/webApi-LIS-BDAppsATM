using ATM_WebApi_Intranet.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using static ATM_WebApi_Intranet.Controllers.FallasUnidadesController;

namespace ATM_WebApi_Intranet.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;

        public EmailService(
            IOptions<EmailSettings> settings,
            ILogger<EmailService> logger,
            IConfiguration configuration)
        {
            _settings = settings.Value;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<bool> SendIngresoNotificationWithImagesAsync(
    int idMovimiento,
    string estatus,
    string usuario,
    List<EquipoInfo> equipos,
    List<FallaConImagen> fallas)
        {
            try
            {
                var recipients = _configuration.GetSection("EmailRecipients:IngresoUnidades").Get<List<string>>();
                var to = string.Join(",", recipients ?? new List<string> { "ejuarez@atm.com.mx" });
                var baseUrl = _configuration.GetValue<string>("AppSettings:BaseUrl") ?? "https://atm.com.mx";

                // 1. Construir HTML de equipos
                var equiposHtml = string.Join("", equipos.Select(e => $@"
            <div class='equipo-item'>
                <span class='icon'>{e.Icono}</span>
                {e.Nombre}
                <span class='check'>✅</span>
            </div>
        "));

                // 2. Construir HTML de fallas CON IMÁGENES
                var fallasHtml = fallas.Any() ? $@"
            <div class='fallas-list'>
                <div class='title'>⚠️ Fallas reportadas ({fallas.Count})</div>
                {string.Join("", fallas.Select(f => $@"
                    <div class='falla-item'>
                        <div class='falla-info'>
                            <strong>🚛 {f.Unidad}</strong>
                            <p>{f.Descripcion}</p>
                            {(!string.IsNullOrEmpty(f.Comentario) ? $"<p class='comentario'>💬 {f.Comentario}</p>" : "")}
                        </div>
                        {(f.ImagenBase64 != null ? $@"
                            <div class='falla-imagen'>
                                <img src='data:image/jpeg;base64,{f.ImagenBase64}' alt='Evidencia' />
                            </div>
                        " : "")}
                    </div>
                "))}
            </div>
        " : $@"
            <div class='sin-fallas'>
                <div class='title'>✅ Sin fallas reportadas</div>
                <p>El equipo ingresó sin novedades.</p>
            </div>
        ";

                // 3. Construir el cuerpo del correo
                var body = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset=""UTF-8"">
            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
            <title>Nuevo Ingreso ATM</title>
            <style>
                * {{ margin: 0; padding: 0; box-sizing: border-box; }}
                
                body {{ 
                    font-family: Arial, Helvetica, sans-serif; 
                    background-color: #f5f7fa; 
                    padding: 20px;
                }}
                
                .container {{ 
                    max-width: 650px; 
                    margin: 0 auto; 
                    background: #ffffff; 
                    border-radius: 16px; 
                    overflow: hidden;
                    box-shadow: 0 4px 24px rgba(0,0,0,0.08);
                }}
                
                .header {{ 
                    background: #1A5F7A; 
                    padding: 24px 30px; 
                    text-align: center;
                }}
                
                .header h1 {{ 
                    color: #ffffff; 
                    font-size: 22px; 
                    font-weight: 700; 
                    margin: 0;
                }}
                
                .header .badge {{ 
                    display: inline-block; 
                    background: rgba(255,255,255,0.2); 
                    color: #fff; 
                    padding: 4px 16px; 
                    border-radius: 20px; 
                    font-size: 12px; 
                    margin-top: 8px;
                }}
                
                .content {{ padding: 30px; color: #333; }}
                
                .greeting {{ font-size: 16px; margin-bottom: 16px; color: #555; }}
                .greeting strong {{ color: #1A5F7A; }}
                
                .summary-table {{ 
                    width: 100%; 
                    border-collapse: collapse; 
                    margin: 16px 0 24px;
                    background: #f8f9fa;
                    border-radius: 12px;
                    overflow: hidden;
                }}
                
                .summary-table tr td {{ 
                    padding: 10px 16px; 
                    border-bottom: 1px solid #e9ecef;
                    font-size: 14px;
                }}
                
                .summary-table tr:last-child td {{ border-bottom: none; }}
                .summary-table .label {{ font-weight: 600; color: #6c757d; width: 120px; }}
                .summary-table .value {{ font-weight: 500; color: #1a1a1a; }}
                
                .status-badge {{ 
                    display: inline-block; 
                    background: #28a745; 
                    color: white; 
                    padding: 2px 14px; 
                    border-radius: 20px; 
                    font-size: 12px; 
                    font-weight: 600;
                }}
                
                .equipos-grid {{ 
                    display: grid; 
                    grid-template-columns: 1fr 1fr; 
                    gap: 8px; 
                    margin: 12px 0 20px;
                }}
                
                .equipo-item {{ 
                    background: #f1f3f5; 
                    padding: 8px 14px; 
                    border-radius: 8px; 
                    font-size: 13px;
                    display: flex;
                    align-items: center;
                    gap: 8px;
                }}
                
                .equipo-item .check {{ color: #28a745; font-weight: bold; margin-left: auto; }}
                
                /* Fallas */
                .fallas-list {{ margin: 12px 0 20px; }}
                
                .falla-item {{ 
                    background: #fff3cd; 
                    padding: 12px 16px; 
                    border-radius: 8px; 
                    margin-bottom: 12px;
                    border-left: 4px solid #ffc107;
                }}
                
                .falla-item:last-child {{ margin-bottom: 0; }}
                
                .falla-info {{ margin-bottom: 8px; }}
                .falla-info p {{ margin: 4px 0 0 0; font-size: 13px; color: #555; }}
                .falla-info .comentario {{ 
                    margin-top: 4px; 
                    font-size: 12px; 
                    color: #666; 
                    font-style: italic;
                    background: rgba(255,255,255,0.6);
                    padding: 4px 8px;
                    border-radius: 4px;
                }}
                
                .falla-imagen {{ 
                    margin-top: 8px;
                    text-align: center;
                }}
                
                .falla-imagen img {{ 
                    max-width: 100%; 
                    max-height: 250px; 
                    border-radius: 8px; 
                    border: 1px solid #ddd;
                    background: #f8f9fa;
                }}
                
                .sin-fallas {{ 
                    background: #d4edda; 
                    padding: 12px 16px; 
                    border-radius: 8px; 
                    border-left: 4px solid #28a745;
                }}
                
                .sin-fallas .title {{ color: #155724; font-weight: 600; font-size: 13px; }}
                .sin-fallas p {{ font-size: 13px; color: #155724; margin: 4px 0 0; }}
                
                .footer {{ 
                    background: #f8f9fa; 
                    padding: 20px 30px; 
                    text-align: center; 
                    font-size: 12px; 
                    color: #adb5bd;
                    border-top: 1px solid #e9ecef;
                }}
                
                .footer a {{ color: #1A5F7A; text-decoration: none; }}
                
                @media (max-width: 480px) {{
                    .content {{ padding: 20px; }}
                    .equipos-grid {{ grid-template-columns: 1fr; }}
                    .summary-table .label {{ width: 80px; font-size: 12px; }}
                    .falla-imagen img {{ max-height: 180px; }}
                }}
            </style>
        </head>
        <body>
            <div class=""container"">
                <div class=""header"">
                    <h1>🚛 Nuevo Ingreso de Unidad</h1>
                    <span class=""badge"">📋 Folio #{idMovimiento}</span>
                </div>
                
                <div class=""content"">
                    <p class=""greeting"">
                        <strong>Hola equipo de Operaciones y Tráfico,</strong>
                    </p>
                    <p style=""color: #555; margin-bottom: 16px;"">
                        Se ha registrado un nuevo ingreso de unidad en el sistema:
                    </p>
                    
                    <table class=""summary-table"">
                        <tr>
                            <td class=""label"">📋 Folio</td>
                            <td class=""value""><strong>#{idMovimiento}</strong> <span class=""status-badge"">{estatus}</span></td>
                        </tr>
                        <tr>
                            <td class=""label"">📅 Fecha</td>
                            <td class=""value"">{DateTime.Now:dd/MM/yyyy HH:mm}</td>
                        </tr>
                        <tr>
                            <td class=""label"">👤 Registro</td>
                            <td class=""value"">{usuario}</td>
                        </tr>
                        <tr>
                            <td class=""label"">🚛 Unidades</td>
                            <td class=""value"">{equipos.Count} equipo(s)</td>
                        </tr>
                        <tr>
                            <td class=""label"">⚠️ Fallas</td>
                            <td class=""value"">{fallas.Count} reportada(s)</td>
                        </tr>
                    </table>
                    
                    <h3 style=""font-size: 14px; color: #495057; margin-bottom: 8px;"">🚛 Equipos registrados</h3>
                    <div class=""equipos-grid"">
                        {equiposHtml}
                    </div>
                    
                    <h3 style=""font-size: 14px; color: #495057; margin-top: 16px; margin-bottom: 8px;"">📸 Evidencia fotográfica</h3>
                    {fallasHtml}
                    
                    <div style=""text-align: center; margin-top: 24px;"">
                        <a href=""{baseUrl}/movimiento/{idMovimiento}"" style=""color: #1A5F7A; font-weight: 600; text-decoration: none;"">
                            🔍 Ver detalles completos en el sistema
                        </a>
                    </div>
                </div>
                
                <div class=""footer"">
                    <p>Este es un correo automático enviado desde el Sistema ATM.</p>
                    <p>ATM - Sistema de Gestión de Flota v1.0</p>
                </div>
            </div>
        </body>
        </html>
        ";

                var subject = $"📥 Nuevo Ingreso de Unidad #{idMovimiento}";
                return await SendEmailAsync(to, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar notificación de ingreso con imágenes #{idMovimiento}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body, List<AttachmentDto>? attachments = null)
        {
            try
            {
                if (string.IsNullOrEmpty(to))
                {
                    _logger.LogWarning("Intento de envío de correo sin destinatario");
                    return false;
                }

                using var smtpClient = new SmtpClient(_settings.SmtpServer, _settings.SmtpPort)
                {
                    Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                    EnableSsl = _settings.EnableSsl,
                    UseDefaultCredentials = false,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 30000 // 30 segundos
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(_settings.FromEmail, _settings.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                    SubjectEncoding = System.Text.Encoding.UTF8,
                    BodyEncoding = System.Text.Encoding.UTF8
                };

                // Agregar destinatarios (separados por coma)
                foreach (var address in to.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mailMessage.To.Add(address.Trim());
                }

                // Agregar adjuntos
                if (attachments != null && attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        if (attachment?.Content == null || attachment.Content.Length == 0) continue;

                        using var ms = new MemoryStream(attachment.Content);
                        var mailAttachment = new Attachment(ms, attachment.FileName ?? "adjunto");
                        mailMessage.Attachments.Add(mailAttachment);
                    }
                }

                await smtpClient.SendMailAsync(mailMessage);

                _logger.LogInformation($"Correo enviado exitosamente a {to}");
                return true;
            }
            catch (SmtpException smtpEx)
            {
                _logger.LogError(smtpEx, $"Error SMTP al enviar correo a {to}: {smtpEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar correo a {to}: {ex.Message}");
                return false;
            }
        }

       

        public async Task<bool> SendValidacionTraficoNotificationAsync(ValidacionTraficoEmailDTO data)
        {
            try
            {
                // Usar la nueva categoría "RevisionGolpesUnidadesTrafico"
                var recipients = _configuration.GetSection("EmailRecipients:RevisionGolpesUnidadesTrafico").Get<List<string>>();

                // Si no hay destinatarios configurados, usar un valor por defecto
                if (recipients == null || !recipients.Any())
                {
                    _logger.LogWarning("No hay destinatarios configurados para RevisionGolpesUnidadesTrafico. Usando destinatario por defecto.");
                    recipients = new List<string> { "ejuarez@atm.com.mx" };
                }

                var to = string.Join(",", recipients);
                var baseUrl = _configuration.GetValue<string>("AppSettings:BaseUrl") ?? "https://atm.com.mx";

                // Determinar el siguiente paso basado en si el incidente era conocido
                var siguientePaso = data.IncidenteConocido
                    ? "El movimiento pasa a Mantenimiento para revisión de golpes."
                    : "⚠️ EL INCIDENTE NO ERA CONOCIDO. Se requiere revisión adicional por parte de Tráfico.";

                // Determinar el nivel de atención
                var nivelAtencion = data.IncidenteConocido
                    ? "🟢 ATENCIÓN NORMAL"
                    : "🔴 ATENCIÓN PRIORITARIA";

                // Construir HTML de equipos
                var equiposHtml = data.Equipos.Any()
                    ? string.Join("", data.Equipos.Select(e => $@"
                <div class='equipo-item'>
                    <span class='icon'>{e.Icono}</span>
                    {e.Nombre}
                    <span class='check'>✅</span>
                </div>
            "))
                    : "<p style='color: #6c757d;'>No hay equipos registrados</p>";

                // Construir estado del incidente
                var incidenteHtml = data.IncidenteConocido
                    ? "<span style='color: #28a745; font-weight: bold; background: #d4edda; padding: 4px 12px; border-radius: 20px;'>✅ CONOCIDO</span>"
                    : "<span style='color: #dc3545; font-weight: bold; background: #f8d7da; padding: 4px 12px; border-radius: 20px;'>❌ NO CONOCIDO</span>";

                // Construir evidencia HTML
                var evidenciaHtml = data.TieneEvidencia
                    ? $@"
                <div class='evidencia-container'>
                    <p style='margin-bottom: 8px; font-weight: 600;'>📸 Evidencia capturada por Tráfico:</p>
                    <img src='data:image/jpeg;base64,{data.EvidenciaBase64}' 
                         alt='Evidencia de validación' 
                         style='max-width: 100%; max-height: 400px; border-radius: 8px; border: 1px solid #ddd;' />
                    <p style='margin-top: 8px; font-size: 12px; color: #6c757d;'>
                        📅 Capturada el: {data.FechaValidacion:dd/MM/yyyy HH:mm}
                    </p>
                </div>
            "
                    : @"
                <div class='evidencia-container' style='background: #f8f9fa; padding: 20px; text-align: center;'>
                    <p style='color: #6c757d; font-style: italic; font-size: 16px;'>
                        📷 No se capturó evidencia fotográfica
                    </p>
                </div>";

                // Construir el cuerpo del correo
                var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Revisión Golpes - Folio #{data.IdMovimiento}</title>
    <style>
        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
        
        body {{ 
            font-family: 'Segoe UI', Arial, Helvetica, sans-serif; 
            background-color: #f0f2f5; 
            padding: 20px;
        }}
        
        .container {{ 
            max-width: 680px; 
            margin: 0 auto; 
            background: #ffffff; 
            border-radius: 16px; 
            overflow: hidden;
            box-shadow: 0 8px 32px rgba(0,0,0,0.12);
        }}
        
        .header {{ 
            background: linear-gradient(135deg, #1A5F7A 0%, #2C7A9E 100%);
            padding: 28px 30px; 
            text-align: center;
            position: relative;
        }}
        
        .header::after {{
            content: '';
            position: absolute;
            bottom: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #FF6B35, #FFD93D, #6BCB77, #4D96FF);
        }}
        
        .header h1 {{ 
            color: #ffffff; 
            font-size: 24px; 
            font-weight: 700; 
            margin: 0;
            letter-spacing: 0.5px;
        }}
        
        .header .badge {{ 
            display: inline-block; 
            background: rgba(255,255,255,0.2); 
            color: #fff; 
            padding: 4px 20px; 
            border-radius: 20px; 
            font-size: 13px; 
            margin-top: 10px;
            font-weight: 500;
        }}
        
        .content {{ padding: 30px; color: #333; }}
        
        .greeting {{ 
            font-size: 16px; 
            margin-bottom: 8px; 
            color: #1a1a1a;
        }}
        
        .greeting strong {{ color: #1A5F7A; }}
        
        .subtitle {{
            font-size: 14px;
            color: #6c757d;
            margin-bottom: 20px;
        }}
        
        .alert-box {{
            padding: 12px 16px;
            border-radius: 8px;
            margin: 16px 0;
            font-weight: 500;
            text-align: center;
        }}
        
        .alert-box.priority {{
            background: #fff3cd;
            border: 1px solid #ffc107;
            color: #856404;
        }}
        
        .alert-box.normal {{
            background: #d4edda;
            border: 1px solid #28a745;
            color: #155724;
        }}
        
        .summary-table {{ 
            width: 100%; 
            border-collapse: collapse; 
            margin: 16px 0 20px;
            background: #f8f9fa;
            border-radius: 12px;
            overflow: hidden;
        }}
        
        .summary-table tr td {{ 
            padding: 10px 16px; 
            border-bottom: 1px solid #e9ecef;
            font-size: 14px;
        }}
        
        .summary-table tr:last-child td {{ border-bottom: none; }}
        .summary-table .label {{ 
            font-weight: 600; 
            color: #495057; 
            width: 140px;
            font-size: 13px;
        }}
        .summary-table .value {{ 
            font-weight: 500; 
            color: #1a1a1a;
            font-size: 13px;
        }}
        
        .status-badge {{ 
            display: inline-block; 
            background: #17a2b8; 
            color: white; 
            padding: 2px 14px; 
            border-radius: 20px; 
            font-size: 11px; 
            font-weight: 600;
        }}
        
        .incidente-box {{
            background: {(data.IncidenteConocido ? "#d4edda" : "#f8d7da")};
            padding: 14px 18px;
            border-radius: 10px;
            border-left: 4px solid {(data.IncidenteConocido ? "#28a745" : "#dc3545")};
            margin: 12px 0;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }}
        
        .incidente-box .label {{
            font-weight: 600;
            color: #495057;
        }}
        
        .comentario-box {{
            background: #f1f3f5;
            padding: 14px 18px;
            border-radius: 10px;
            margin: 12px 0 16px;
            border-left: 4px solid #6c757d;
        }}
        
        .comentario-box .comentario-label {{
            font-weight: 600;
            color: #495057;
            font-size: 13px;
            display: block;
            margin-bottom: 4px;
        }}
        
        .comentario-box p {{
            margin: 0;
            color: #1a1a1a;
            font-size: 14px;
            line-height: 1.5;
        }}
        
        .equipos-grid {{ 
            display: grid; 
            grid-template-columns: 1fr 1fr; 
            gap: 8px; 
            margin: 12px 0 20px;
        }}
        
        .equipo-item {{ 
            background: #f1f3f5; 
            padding: 8px 14px; 
            border-radius: 8px; 
            font-size: 13px;
            display: flex;
            align-items: center;
            gap: 8px;
            font-weight: 500;
        }}
        
        .equipo-item .check {{ color: #28a745; font-weight: bold; margin-left: auto; }}
        
        .evidencia-container {{
            margin: 16px 0;
            padding: 16px;
            background: #f8f9fa;
            border-radius: 12px;
            border: 1px solid #e9ecef;
            text-align: center;
        }}
        
        .evidencia-container img {{
            max-width: 100%;
            max-height: 400px;
            border-radius: 8px;
            border: 1px solid #ddd;
        }}
        
        .fallas-info {{
            margin-top: 16px;
            padding: 14px 16px;
            background: #fff3cd;
            border-radius: 10px;
            border-left: 4px solid #ffc107;
        }}
        
        .fallas-info strong {{
            color: #856404;
        }}
        
        .next-step {{
            margin: 20px 0 16px;
            padding: 14px 16px;
            border-radius: 10px;
            background: #e7f3ff;
            border: 1px solid #b8daff;
            text-align: center;
        }}
        
        .next-step p {{
            margin: 0;
            color: #004085;
            font-weight: 500;
        }}
        
        .btn-container {{
            text-align: center;
            margin: 24px 0 8px;
        }}
        
        .btn {{
            display: inline-block;
            background-color: #1A5F7A;
            color: white;
            padding: 12px 32px;
            text-decoration: none;
            border-radius: 8px;
            font-weight: 600;
            transition: background-color 0.3s;
        }}
        
        .btn:hover {{
            background-color: #134b61;
        }}
        
        .footer {{ 
            background: #f8f9fa; 
            padding: 20px 30px; 
            text-align: center; 
            font-size: 12px; 
            color: #adb5bd;
            border-top: 1px solid #e9ecef;
        }}
        
        .footer p {{ margin: 2px 0; }}
        .footer a {{ color: #1A5F7A; text-decoration: none; }}
        
        @media (max-width: 480px) {{
            .content {{ padding: 20px; }}
            .equipos-grid {{ grid-template-columns: 1fr; }}
            .summary-table .label {{ width: 90px; font-size: 12px; }}
            .incidente-box {{ flex-direction: column; gap: 8px; text-align: center; }}
            .header h1 {{ font-size: 20px; }}
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔍 Revisión de Golpes - Unidades</h1>
            <span class='badge'>📋 Folio #{data.IdMovimiento}</span>
        </div>
        
        <div class='content'>
            <p class='greeting'>
                <strong>Hola equipo,</strong>
            </p>
            <p class='subtitle'>
                Se ha realizado la revisión de golpes para el movimiento <strong>#{data.IdMovimiento}</strong>
            </p>
            
            <div class='alert-box {(data.IncidenteConocido ? "normal" : "priority")}'>
                <strong>📌 {nivelAtencion}</strong>
            </div>
            
            <table class='summary-table'>
                <tr>
                    <td class='label'>📋 Folio</td>
                    <td class='value'><strong>#{data.IdMovimiento}</strong> <span class='status-badge'>{data.Estatus}</span></td>
                </tr>
                <tr>
                    <td class='label'>📅 Fecha</td>
                    <td class='value'>{data.FechaValidacion:dd/MM/yyyy HH:mm}</td>
                </tr>
                <tr>
                    <td class='label'>👤 Validado por</td>
                    <td class='value'><strong>{data.UsuarioValidacion}</strong></td>
                </tr>
                {(data.Operador != null ? $"<tr><td class='label'>👨‍✈️ Operador</td><td class='value'>{data.Operador}</td></tr>" : "")}
                {(data.Cliente != null ? $"<tr><td class='label'>🏢 Cliente</td><td class='value'>{data.Cliente}</td></tr>" : "")}
                {(data.Producto != null ? $"<tr><td class='label'>📦 Producto</td><td class='value'>{data.Producto}</td></tr>" : "")}
                {(data.Ruta != null ? $"<tr><td class='label'>🛤️ Ruta</td><td class='value'>{data.Ruta}</td></tr>" : "")}
                <tr>
                    <td class='label'>🚛 Configuración</td>
                    <td class='value'>{data.Configuracion}</td>
                </tr>
                <tr>
                    <td class='label'>⚠️ Fallas</td>
                    <td class='value'>{(data.TotalFallas > 0 ? $"{data.TotalFallas} reportada(s)" : "Sin fallas")}</td>
                </tr>
            </table>
            
            <div class='incidente-box'>
                <span class='label'>❓ Incidente conocido:</span>
                {incidenteHtml}
            </div>
            
            <div class='comentario-box'>
                <span class='comentario-label'>💬 Comentario del validador:</span>
                <p>""{data.ComentarioBreve}""</p>
            </div>
            
            <h3 style='font-size: 14px; color: #495057; margin: 16px 0 8px;'>🚛 Equipos registrados en el movimiento</h3>
            <div class='equipos-grid'>
                {equiposHtml}
            </div>
            
            <h3 style='font-size: 14px; color: #495057; margin: 16px 0 8px;'>📸 Evidencia de la revisión</h3>
            {evidenciaHtml}
            
            {(data.TotalFallas > 0 ? $@"
                <div class='fallas-info'>
                    <strong>⚠️ Nota importante:</strong> El movimiento tiene <strong>{data.TotalFallas}</strong> falla(s) reportada(s). 
                    <br />
                    {(data.IncidenteConocido ? "✅ El incidente era conocido por Tráfico. Procede a Mantenimiento." : "❌ El incidente NO era conocido por Tráfico. Requiere revisión prioritaria.")}
                </div>
            " : $@"
                <div class='fallas-info' style='background: #d4edda; border-left-color: #28a745;'>
                    <strong>✅ Sin fallas reportadas:</strong> El movimiento no presenta novedades.
                </div>
            ")}
            
            <div class='next-step'>
                <p>
                    {(data.IncidenteConocido ? "✅ " + siguientePaso : "⚠️ " + siguientePaso)}
                </p>
            </div>
            
            <div class='btn-container'>
                <a href='{baseUrl}/movimiento/{data.IdMovimiento}' class='btn'>
                    🔍 Ver detalles completos
                </a>
            </div>
            
            <p style='margin-top: 16px; font-size: 12px; color: #6c757d; text-align: center;'>
                {(data.IncidenteConocido ? "🟢" : "🔴")} Este movimiento está en estado <strong>EN_VALIDACION_TRAFICO</strong>
            </p>
        </div>
        
        <div class='footer'>
            <p>📧 Este es un correo automático enviado desde el Sistema ATM de Gestión de Flota.</p>
            <p>© 2024 ATM - Sistema de Gestión de Flota v1.0</p>
            <p style='margin-top: 4px; font-size: 11px;'>
                <a href='mailto:soporte@atm.com.mx'>Reportar problemas con este correo</a>
            </p>
        </div>
    </div>
</body>
</html>";

                var subject = $"[ATM] Revisión Golpes - Folio #{data.IdMovimiento} - {(data.IncidenteConocido ? "CONOCIDO ✅" : "NO CONOCIDO ⚠️")}";

                return await SendEmailAsync(to, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al enviar notificación de validación #{data.IdMovimiento}: {ex.Message}");
                return false;
            }
        }

        // Agregar al final de EmailService.cs o en DTOs/ValidacionTraficoEmailDTO.cs

        /// <summary>
        /// DTO para el correo de validación de Tráfico
        /// </summary>
        public class ValidacionTraficoEmailDTO
        {
            public int IdMovimiento { get; set; }
            public string Estatus { get; set; } = string.Empty;
            public string UsuarioValidacion { get; set; } = string.Empty;
            public DateTime FechaValidacion { get; set; }
            public bool IncidenteConocido { get; set; }
            public string ComentarioBreve { get; set; } = string.Empty;
            public string? EvidenciaBase64 { get; set; }
            public bool TieneEvidencia => !string.IsNullOrEmpty(EvidenciaBase64);

            // Datos adicionales del movimiento
            public string Configuracion { get; set; } = string.Empty;
            public string? Operador { get; set; }
            public string? Cliente { get; set; }
            public string? Producto { get; set; }
            public string? Ruta { get; set; }
            public List<EquipoInfo> Equipos { get; set; } = new();
            public int TotalFallas { get; set; }
        }
    
    
    }
}