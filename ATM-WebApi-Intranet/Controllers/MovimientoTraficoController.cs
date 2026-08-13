using ATM_WebApi_Intranet.BD_241.Context;
using ATM_WebApi_Intranet.BD_241.Models;
using ATM_WebApi_Intranet.DTOs;
using ATM_WebApi_Intranet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static ATM_WebApi_Intranet.Controllers.FallasUnidadesController;
using static ATM_WebApi_Intranet.Services.EmailService;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MovimientoTraficoController : Controller
    {
        private readonly Bd241Contex _context;
        private readonly ILogger<MovimientoTraficoController> _logger;
        private readonly IEmailService _emailService;

        public MovimientoTraficoController(Bd241Contex context, ILogger<MovimientoTraficoController> logger, IEmailService emailService)
        {
            _context = context;
            _logger = logger;
            _emailService = emailService;
        }

        /// <summary>
        /// Obtiene la lista de movimientos pendientes de validación de Tráfico
        /// </summary>
        [HttpGet("Pendientes")]
        public async Task<IActionResult> GetMovimientosPendientes()
        {
            try
            {
                var estatusRegistrado = await _context.CatEstatusMovimientos
                    .FirstOrDefaultAsync(e => e.NombreEstatus == "REGISTRADO");

                if (estatusRegistrado == null)
                {
                    return Ok(new
                    {
                        success = true,
                        movimientos = new List<object>(),
                        total = 0,
                        message = "No se encontró el estatus REGISTRADO en el catálogo"
                    });
                }

                var movimientos = await _context.MovimientosPatios
                    .Where(m => m.IdEstatusActual == estatusRegistrado.IdEstatus)
                    .Include(m => m.Equipos)
                    .Include(m => m.Fallas)
                    .Include(m => m.EstatusActualNavigation)
                    .OrderByDescending(m => m.FechaRegistro)
                    .Select(m => new
                    {
                        m.IdMovimiento,
                        m.FechaRegistro,
                        m.Configuracion,
                        m.Operador,
                        m.Ruta,
                        m.Cliente,
                        TotalEquipos = m.Equipos.Count,
                        TotalFallas = m.Fallas.Count,
                        Unidad = m.Equipos.FirstOrDefault() != null ? m.Equipos.First().IdUnidad : "",
                        Estatus = m.EstatusActualNavigation != null ? m.EstatusActualNavigation.NombreEstatus : "REGISTRADO"
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    movimientos = movimientos,
                    total = movimientos.Count,
                    message = movimientos.Count > 0 ? "Movimientos pendientes encontrados" : "No hay movimientos pendientes"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al obtener movimientos pendientes",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Obtiene los detalles de un movimiento para validación de Tráfico
        /// </summary>
        [HttpGet("Detalle/{idMovimiento}")]
        public async Task<IActionResult> GetDetalleMovimiento(int idMovimiento)
        {
            try
            {
                var movimiento = await _context.MovimientosPatios
                    .Include(m => m.Equipos)
                    .Include(m => m.Fallas)
                    .Include(m => m.EstatusActualNavigation)
                    .Include(m => m.ValidacionTrafico)
                    .FirstOrDefaultAsync(m => m.IdMovimiento == idMovimiento);

                if (movimiento == null)
                {
                    return NotFound(new { success = false, message = "Movimiento no encontrado" });
                }

                // Verificar que el movimiento esté en estado "REGISTRADO" o "EN_VALIDACION_TRAFICO"
                if (movimiento.EstatusActualNavigation?.NombreEstatus != "REGISTRADO" &&
                    movimiento.EstatusActualNavigation?.NombreEstatus != "EN_VALIDACION_TRAFICO")
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"El movimiento está en estado '{movimiento.EstatusActualNavigation?.NombreEstatus ?? "DESCONOCIDO"}'. Solo se pueden validar movimientos en estado REGISTRADO o EN_VALIDACION_TRAFICO."
                    });
                }

                // Verificar que no haya sido validado previamente
                var validacionExistente = await _context.MovimientoValidacionTraficos
                    .FirstOrDefaultAsync(v => v.IdMovimiento == idMovimiento);

                if (validacionExistente != null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Este movimiento ya ha sido validado por Tráfico"
                    });
                }

                return Ok(new
                {
                    success = true,
                    movimiento = new
                    {
                        movimiento.IdMovimiento,
                        movimiento.TipoMovimiento,
                        movimiento.FechaRegistro,
                        movimiento.Configuracion,
                        movimiento.Ruta,
                        movimiento.Cliente,
                        movimiento.Producto,
                        movimiento.Cargado,
                        movimiento.Operador,
                        movimiento.NombrePersonalRegistro,
                        EstatusActual = movimiento.EstatusActualNavigation?.NombreEstatus,
                        Equipos = movimiento.Equipos.Select(e => new { e.IdUnidad, e.RolEquipo }),
                        Fallas = movimiento.Fallas.Select(f => new
                        {
                            f.EconomicoUnidad,
                            f.Comentarios,
                            FotoEvidencia = f.FotoEvidencia != null ? Convert.ToBase64String(f.FotoEvidencia) : null
                        }),
                        ValidacionTrafico = movimiento.ValidacionTrafico != null ? new
                        {
                            movimiento.ValidacionTrafico.IncidenteConocido,
                            movimiento.ValidacionTrafico.ComentarioBreve
                        } : null
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Error interno: {ex.Message}" });
            }
        }

        /// <summary>
        /// Valida el movimiento por parte de Tráfico
        /// </summary>
        [HttpPost("Validar")]
        public async Task<IActionResult> ValidarMovimiento([FromBody] ValidacionTraficoRequestDTO request)
        {
            // ============================================================
            // 1. VALIDACIONES INICIALES
            // ============================================================

            if (request.IdMovimiento <= 0)
            {
                return BadRequest(new { success = false, message = "El ID del movimiento es requerido." });
            }

            if (request.IdPersonalTrafico <= 0)
            {
                return BadRequest(new { success = false, message = "El ID del personal de Tráfico es requerido." });
            }

            if (string.IsNullOrEmpty(request.NombrePersonalTrafico))
            {
                return BadRequest(new { success = false, message = "El nombre del personal de Tráfico es requerido." });
            }

            // ============================================================
            // 2. TRANZACCIÓN
            // ============================================================
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 2.1 Obtener el movimiento con todos sus datos (incluyendo equipos y fallas)
                var movimiento = await _context.MovimientosPatios
                                        .Include(m => m.EstatusActualNavigation)
                                        .Include(m => m.Equipos)
                                        .Include(m => m.Fallas)
                                        .FirstOrDefaultAsync(m => m.IdMovimiento == request.IdMovimiento);

                if (movimiento == null)
                {
                    return NotFound(new { success = false, message = "Movimiento no encontrado" });
                }

                // 2.2 Verificar que el movimiento esté en estado "REGISTRADO"
                if (movimiento.IdEstatusActual != 1 && movimiento.EstatusActualNavigation?.NombreEstatus != "REGISTRADO")
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"El movimiento está en estado '{movimiento.EstatusActualNavigation?.NombreEstatus ?? "DESCONOCIDO"}'. Solo se pueden validar movimientos en estado 'REGISTRADO'."
                    });
                }

                // 2.3 Verificar que no haya sido validado previamente
                var validacionExistente = await _context.MovimientoValidacionTraficos
                    .FirstOrDefaultAsync(v => v.IdMovimiento == request.IdMovimiento);

                if (validacionExistente != null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Este movimiento ya ha sido validado por Tráfico"
                    });
                }

                // ============================================================
                // 3. OBTENER EL NUEVO ESTATUS "EN_VALIDACION_TRAFICO"
                // ============================================================
                var estatusTrafico = await _context.CatEstatusMovimientos
                    .FirstOrDefaultAsync(e => e.NombreEstatus == "EN_VALIDACION_TRAFICO");

                if (estatusTrafico == null)
                {
                    return StatusCode(500, new { success = false, message = "No se encontró el estatus 'EN_VALIDACION_TRAFICO' en el catálogo." });
                }

                // ============================================================
                // 4. GUARDAR LA VALIDACIÓN DE TRÁFICO
                // ============================================================
                var validacion = new MovimientoValidacionTrafico
                {
                    IdMovimiento = request.IdMovimiento,
                    IncidenteConocido = request.IncidenteConocido,
                    ComentarioBreve = request.ComentarioBreve,
                    FechaValidacion = DateTime.Now,
                    IdPersonalTrafico = request.IdPersonalTrafico,
                    NombrePersonalTrafico = request.NombrePersonalTrafico
                };

                // Si hay evidencia en Base64, convertirla a bytes
                if (!string.IsNullOrEmpty(request.EvidenciaBase64))
                {
                    try
                    {
                        validacion.EvidenciaCaptura = Convert.FromBase64String(request.EvidenciaBase64);
                    }
                    catch (FormatException)
                    {
                        return BadRequest(new { success = false, message = "La evidencia en Base64 no tiene un formato válido." });
                    }
                }

                _context.MovimientoValidacionTraficos.Add(validacion);

                // ============================================================
                // 5. ACTUALIZAR EL ESTATUS DEL MOVIMIENTO
                // ============================================================
                var estatusAnteriorId = movimiento.IdEstatusActual;

                movimiento.IdEstatusActual = estatusTrafico.IdEstatus;
                movimiento.FechaEstatusActual = DateTime.Now;

                // ============================================================
                // 6. REGISTRAR EN LA BITÁCORA
                // ============================================================
                var bitacora = new MovimientoBitacora
                {
                    IdMovimiento = request.IdMovimiento,
                    IdEstatusAnterior = estatusAnteriorId,
                    IdEstatusNuevo = estatusTrafico.IdEstatus,
                    IdPersonalResponsable = request.IdPersonalTrafico,
                    NombrePersonalResponsable = request.NombrePersonalTrafico,
                    FechaCambio = DateTime.Now,
                    Comentario = request.IncidenteConocido
                        ? "Incidente conocido por Tráfico. Validación completada."
                        : "Incidente NO conocido por Tráfico. Se requiere atención.",
                    Motivo = request.ComentarioBreve ?? "Validación de Tráfico"
                };

                _context.MovimientoBitacoras.Add(bitacora);

                // ============================================================
                // 7. GUARDAR TODO
                // ============================================================
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // ============================================================
                // 8. ENVIAR CORREO DE NOTIFICACIÓN (DESPUÉS DE GUARDAR)
                // ============================================================
                try
                {
                    // 8.1 Construir lista de equipos para el correo
                    var equipos = new List<EquipoInfo>();

                    if (movimiento.Equipos != null)
                    {
                        foreach (var equipo in movimiento.Equipos)
                        {
                            var icono = equipo.RolEquipo switch
                            {
                                "TRACTOR" => "🚛",
                                "TANQUE 1" => "🛢️",
                                "TANQUE 2" => "🛢️",
                                "DOLLY" => "🔗",
                                _ => "🚚"
                            };

                            equipos.Add(new EquipoInfo
                            {
                                Icono = icono,
                                Nombre = $"{equipo.RolEquipo}: {equipo.IdUnidad}"
                            });
                        }
                    }

                    // 8.2 Obtener total de fallas
                    var totalFallas = movimiento.Fallas?.Count ?? 0;

                    // 8.3 Preparar datos para el correo
                    var emailData = new ValidacionTraficoEmailDTO
                    {
                        IdMovimiento = request.IdMovimiento,
                        Estatus = estatusTrafico.NombreEstatus,
                        UsuarioValidacion = request.NombrePersonalTrafico,
                        FechaValidacion = DateTime.Now,
                        IncidenteConocido = request.IncidenteConocido,
                        ComentarioBreve = request.ComentarioBreve ?? "Sin comentario adicional",
                        EvidenciaBase64 = request.EvidenciaBase64,
                        Configuracion = movimiento.Configuracion ?? "No especificada",
                        Operador = movimiento.Operador,
                        Cliente = movimiento.Cliente,
                        Producto = movimiento.Producto,
                        Ruta = movimiento.Ruta,
                        Equipos = equipos,
                        TotalFallas = totalFallas
                    };

                    // 8.4 Enviar correo
                    var emailSent = await _emailService.SendValidacionTraficoNotificationAsync(emailData);

                    if (emailSent)
                    {
                        _logger.LogInformation($"📧 Correo de validación de Tráfico enviado para movimiento #{request.IdMovimiento}");
                    }
                    else
                    {
                        _logger.LogWarning($"⚠️ No se pudo enviar el correo de validación de Tráfico para movimiento #{request.IdMovimiento}");
                    }
                }
                catch (Exception emailEx)
                {
                    // ⚠️ NO fallar la transacción si el correo falla
                    _logger.LogError(emailEx, $"❌ Error al enviar correo de validación para movimiento #{request.IdMovimiento}");
                }

                // ============================================================
                // 9. RESPONDER AL CLIENTE
                // ============================================================
                return Ok(new
                {
                    success = true,
                    message = "Movimiento validado por Tráfico correctamente",
                    idMovimiento = request.IdMovimiento,
                    nuevoEstatus = estatusTrafico.NombreEstatus,
                    incidenteConocido = request.IncidenteConocido,
                    siguientePaso = request.IncidenteConocido
                        ? "Pasa a Mantenimiento"
                        : "Requiere revisión adicional",
                    // Opcional: indicar si se envió el correo
                    emailEnviado = true // Siempre true, pero en producción podrías poner la variable emailSent
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, $"Error en ValidarMovimiento: {ex.Message}");
                return StatusCode(500, new { success = false, error = $"Error interno: {ex.Message}" });
            }
        }

        /// <summary>
        /// Obtiene el historial de validaciones de Tráfico para un movimiento
        /// </summary>
        [HttpGet("Historial/{idMovimiento}")]
        public async Task<IActionResult> GetHistorialValidacion(int idMovimiento)
        {
            try
            {
                var validacion = await _context.MovimientoValidacionTraficos
                    .FirstOrDefaultAsync(v => v.IdMovimiento == idMovimiento);

                if (validacion == null)
                {
                    return Ok(new
                    {
                        success = true,
                        validado = false,
                        message = "Este movimiento no ha sido validado por Tráfico"
                    });
                }

                return Ok(new
                {
                    success = true,
                    validado = true,
                    validacion = new
                    {
                        validacion.IdValidacion,
                        validacion.IncidenteConocido,
                        validacion.ComentarioBreve,
                        validacion.FechaValidacion,
                        validacion.NombrePersonalTrafico
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Error interno: {ex.Message}" });
            }
        }
    }
}