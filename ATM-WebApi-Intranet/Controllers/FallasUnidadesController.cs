using ATM_WebApi_Intranet.BD_241.Context;
using ATM_WebApi_Intranet.BD_241.Models;
using ATM_WebApi_Intranet.DTOs;
using ATM_WebApi_Intranet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FallasUnidadesController : Controller
    {
        private readonly Bd241Contex _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FallasUnidadesController> _logger;

        public FallasUnidadesController(Bd241Contex context, IEmailService emailService, IConfiguration configuration, ILogger<FallasUnidadesController> logger)
        {
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }


        /// <summary>
        /// Obtiene los catálogos de tipos de falla y componentes para el registro de fallas de unidades
        /// </summary>
        [HttpGet("CatalogosFallas")]
        public async Task<IActionResult> GetCatalogosFallas()
        {
            try
            {
                // ✅ Ejecutar primero tipos de falla
                var tiposFalla = await _context.CatTiposFallas
                    .Where(f => f.Activo)
                    .Select(f => new
                    {
                        idFalla = f.IdFalla,
                        descripcion = f.Descripcion
                    })
                    .ToListAsync();

                // ✅ Luego ejecutar componentes (secuencial)
                var componentes = await _context.CatComponentesInspeccions
                    .Where(c => c.Activo)
                    .Select(c => new
                    {
                        idComponente = c.IdComponente,
                        tipoUnidad = c.TipoUnidad,
                        zona = c.Zona,
                        nombreComponente = c.NombreComponente
                    })
                    .ToListAsync();

                var catalogos = new
                {
                    TiposFalla = tiposFalla,
                    Componentes = componentes
                };

                return Ok(catalogos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error interno al obtener los catálogos de fallas",
                    error = ex.Message
                });
            }
        }


        [HttpPost("GuardarIngreso")]
        public async Task<IActionResult> GuardarIngreso([FromBody] GuardarIngresoRequestDTO request)
        {
            // Validación inicial
            if (string.IsNullOrEmpty(request.IdTractor) && string.IsNullOrEmpty(request.IdTanque1))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Debe especificar al menos una unidad para el ingreso.",
                    code = "UNIDAD_REQUERIDA"
                });
            }

            if (request.IdPersonalRegistro <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "El ID del personal de registro es requerido.",
                    code = "PERSONAL_REQUERIDO"
                });
            }

            if (string.IsNullOrEmpty(request.NombrePersonalRegistro))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "El nombre del personal de registro es requerido.",
                    code = "NOMBRE_REQUERIDO"
                });
            }

            string configuracionCalculada = "SOLO TRACTOR";
            if (!string.IsNullOrEmpty(request.IdTanque1) && !string.IsNullOrEmpty(request.IdTanque2))
            {
                configuracionCalculada = "FULL";
            }
            else if (!string.IsNullOrEmpty(request.IdTanque1))
            {
                configuracionCalculada = "SENCILLO";
            }

            bool vieneCargado = !string.IsNullOrEmpty(request.Producto);

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. OBTENER EL ESTATUS "REGISTRADO"
                var estatusRegistrado = await _context.CatEstatusMovimientos
                    .FirstOrDefaultAsync(e => e.NombreEstatus == "REGISTRADO");

                if (estatusRegistrado == null)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "No se encontró el estatus 'REGISTRADO' en el catálogo.",
                        code = "ESTATUS_NO_EXISTE",
                        suggestion = "Ejecuta: INSERT INTO CatEstatusMovimiento (NombreEstatus, Etapa, Orden, Activo, Descripcion, ColorHex) VALUES ('REGISTRADO', 'INICIO', 0, 1, 'Movimiento registrado en el sistema', '#3498DB')"
                    });
                }

                // 2. CREAR EL MOVIMIENTO
                var nuevoMovimiento = new MovimientosPatio
                {
                    TipoMovimiento = "INGRESO",
                    EsManual = request.EsManual,
                    Configuracion = configuracionCalculada,
                    Ruta = request.Ruta,
                    Cliente = request.Cliente,
                    Producto = request.Producto,
                    Cargado = vieneCargado,
                    Operador = request.Operador,
                    IdEstatusViaje = request.IdEstatusViaje,
                    DescripcionEstatus = request.DescripcionEstatus,
                    FechaEstatus = request.FechaEstatus,
                    IdPersonalRegistro = request.IdPersonalRegistro,
                    NombrePersonalRegistro = request.NombrePersonalRegistro,
                    FechaRegistro = DateTime.Now,
                    IdEstatusActual = estatusRegistrado.IdEstatus,
                    FechaEstatusActual = DateTime.Now,
                    Finalizado = false,
                    EnProcesoLiquidacion = false,
                    Liquidado = false,
                    TotalCostoAcumulado = 0,
                    TotalAbonado = 0,
                    SaldoPendiente = 0,
                    MontoAjustadoPorLiquidaciones = 0,
                };

                _context.MovimientosPatios.Add(nuevoMovimiento);
                await _context.SaveChangesAsync();

                // 3. AGREGAR EQUIPOS
                if (!string.IsNullOrEmpty(request.IdTractor))
                {
                    _context.MovimientosPatioDetalleEquipos.Add(new MovimientosPatioDetalleEquipo
                    {
                        IdMovimiento = nuevoMovimiento.IdMovimiento,
                        IdUnidad = request.IdTractor,
                        RolEquipo = "TRACTOR"
                    });
                }

                if (!string.IsNullOrEmpty(request.IdTanque1))
                {
                    _context.MovimientosPatioDetalleEquipos.Add(new MovimientosPatioDetalleEquipo
                    {
                        IdMovimiento = nuevoMovimiento.IdMovimiento,
                        IdUnidad = request.IdTanque1,
                        RolEquipo = "TANQUE 1"
                    });
                }

                if (!string.IsNullOrEmpty(request.IdDolly))
                {
                    _context.MovimientosPatioDetalleEquipos.Add(new MovimientosPatioDetalleEquipo
                    {
                        IdMovimiento = nuevoMovimiento.IdMovimiento,
                        IdUnidad = request.IdDolly,
                        RolEquipo = "DOLLY"
                    });
                }

                if (!string.IsNullOrEmpty(request.IdTanque2))
                {
                    _context.MovimientosPatioDetalleEquipos.Add(new MovimientosPatioDetalleEquipo
                    {
                        IdMovimiento = nuevoMovimiento.IdMovimiento,
                        IdUnidad = request.IdTanque2,
                        RolEquipo = "TANQUE 2"
                    });
                }

                // 4. AGREGAR FALLAS CON VALIDACIONES
                var erroresFallas = new List<string>();
                var fallasGuardadas = new List<InspeccionDetalleFalla>();

                if (request.Fallas != null && request.Fallas.Count > 0)
                {
                    foreach (var fallaDto in request.Fallas)
                    {
                        var componente = await _context.CatComponentesInspeccions
                            .FirstOrDefaultAsync(c => c.IdComponente == fallaDto.IdComponente);

                        if (componente == null)
                        {
                            erroresFallas.Add($"Componente con ID {fallaDto.IdComponente} no existe en Cat_ComponentesInspeccion");
                            continue;
                        }

                        var falla = await _context.CatTiposFallas
                            .FirstOrDefaultAsync(f => f.IdFalla == fallaDto.IdFalla);

                        if (falla == null)
                        {
                            erroresFallas.Add($"Tipo de falla con ID {fallaDto.IdFalla} no existe en Cat_TiposFalla");
                            continue;
                        }

                        byte[] fotoBytes = null;
                        if (!string.IsNullOrEmpty(fallaDto.FotoBase64))
                        {
                            try
                            {
                                fotoBytes = Convert.FromBase64String(fallaDto.FotoBase64);
                            }
                            catch (FormatException ex)
                            {
                                erroresFallas.Add($"Error en imagen Base64 para {fallaDto.EconomicoUnidad}: {ex.Message}");
                            }
                        }

                        fallasGuardadas.Add(new InspeccionDetalleFalla
                        {
                            IdMovimiento = nuevoMovimiento.IdMovimiento,
                            EconomicoUnidad = fallaDto.EconomicoUnidad,
                            IdComponente = fallaDto.IdComponente,
                            IdFalla = fallaDto.IdFalla,
                            Comentarios = fallaDto.Comentarios,
                            FotoEvidencia = fotoBytes,
                            FechaRegistro = DateTime.Now
                        });
                    }

                    if (erroresFallas.Any())
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            success = false,
                            message = "Error en una o más fallas",
                            code = "FALLAS_INVALIDAS",
                            errores = erroresFallas,
                            totalFallas = request.Fallas.Count,
                            fallasValidas = fallasGuardadas.Count,
                            fallasInvalidas = erroresFallas.Count
                        });
                    }

                    _context.InspeccionDetalleFallas.AddRange(fallasGuardadas);
                }

                // 5. GUARDAR CAMBIOS
                await _context.SaveChangesAsync();

                // 6. REGISTRAR EN BITÁCORA
                var bitacora = new MovimientoBitacora
                {
                    IdMovimiento = nuevoMovimiento.IdMovimiento,
                    IdEstatusAnterior = estatusRegistrado.IdEstatus,
                    IdEstatusNuevo = estatusRegistrado.IdEstatus,
                    IdPersonalResponsable = request.IdPersonalRegistro,
                    NombrePersonalResponsable = request.NombrePersonalRegistro,
                    FechaCambio = DateTime.Now,
                    Comentario = "Movimiento registrado en el sistema",
                    Motivo = "Ingreso de unidad"
                };
                _context.MovimientoBitacoras.Add(bitacora);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // ============================================================
                // ✅ 7. ENVIAR CORREO DE NOTIFICACIÓN (DESPUÉS DE GUARDAR)
                // ============================================================
                try
                {
                    // 7.1 Construir lista de equipos
                    var equipos = new List<EquipoInfo>();
                    if (!string.IsNullOrEmpty(request.IdTractor))
                        equipos.Add(new EquipoInfo { Icono = "🚛", Nombre = $"Tractor: {request.IdTractor}" });
                    if (!string.IsNullOrEmpty(request.IdTanque1))
                        equipos.Add(new EquipoInfo { Icono = "🛢️", Nombre = $"Tanque 1: {request.IdTanque1}" });
                    if (!string.IsNullOrEmpty(request.IdDolly))
                        equipos.Add(new EquipoInfo { Icono = "🔗", Nombre = $"Dolly: {request.IdDolly}" });
                    if (!string.IsNullOrEmpty(request.IdTanque2))
                        equipos.Add(new EquipoInfo { Icono = "🛢️", Nombre = $"Tanque 2: {request.IdTanque2}" });

                    // 7.2 Construir lista de fallas con imágenes
                    var fallasConImagen = new List<FallaConImagen>();
                    if (request.Fallas != null)
                    {
                        foreach (var f in request.Fallas)
                        {
                            var componente = await _context.CatComponentesInspeccions
                                .FirstOrDefaultAsync(c => c.IdComponente == f.IdComponente);
                            var falla = await _context.CatTiposFallas
                                .FirstOrDefaultAsync(t => t.IdFalla == f.IdFalla);

                            fallasConImagen.Add(new FallaConImagen
                            {
                                Unidad = f.EconomicoUnidad,
                                Descripcion = $"{componente?.NombreComponente ?? "Componente #" + f.IdComponente} - {falla?.Descripcion ?? "Falla #" + f.IdFalla}",
                                Comentario = f.Comentarios,
                                ImagenBase64 = f.FotoBase64
                            });
                        }
                    }

                    // 7.3 Enviar correo
                    var emailSent = await _emailService.SendIngresoNotificationWithImagesAsync(
                        nuevoMovimiento.IdMovimiento,
                        estatusRegistrado.NombreEstatus,
                        request.NombrePersonalRegistro,
                        equipos,
                        fallasConImagen
                    );

                    if (emailSent)
                    {
                        _logger.LogInformation($"📧 Correo de notificación enviado para movimiento #{nuevoMovimiento.IdMovimiento}");
                    }
                    else
                    {
                        _logger.LogWarning($"⚠️ No se pudo enviar el correo de notificación para movimiento #{nuevoMovimiento.IdMovimiento}");
                    }
                }
                catch (Exception emailEx)
                {
                    // ⚠️ NO fallar la transacción si el correo falla
                    _logger.LogError(emailEx, $"❌ Error al enviar correo para movimiento #{nuevoMovimiento.IdMovimiento}");
                }

                // ============================================================
                // ✅ 8. RESPONDER AL CLIENTE
                // ============================================================
                return Ok(new
                {
                    success = true,
                    mensaje = "Ingreso registrado correctamente",
                    idMovimiento = nuevoMovimiento.IdMovimiento,
                    estatus = estatusRegistrado.NombreEstatus,
                    fallasRegistradas = request.Fallas?.Count ?? 0,
                    detalle = new
                    {
                        equipos = new
                        {
                            tractor = !string.IsNullOrEmpty(request.IdTractor),
                            tanque1 = !string.IsNullOrEmpty(request.IdTanque1),
                            dolly = !string.IsNullOrEmpty(request.IdDolly),
                            tanque2 = !string.IsNullOrEmpty(request.IdTanque2)
                        },
                        totalFallas = request.Fallas?.Count ?? 0
                    }
                });
            }
            catch (DbUpdateException dbEx)
            {
                await transaction.RollbackAsync();

                var errorMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                var sqlError = "Error desconocido";

                if (errorMessage.Contains("FOREIGN KEY"))
                {
                    if (errorMessage.Contains("CatComponentesInspeccion"))
                        sqlError = "El componente seleccionado no existe en el catálogo de componentes.";
                    else if (errorMessage.Contains("CatTiposFalla"))
                        sqlError = "El tipo de falla seleccionado no existe en el catálogo de fallas.";
                    else if (errorMessage.Contains("MovimientosPatio"))
                        sqlError = "Error de relación con el movimiento principal.";
                    else
                        sqlError = "Error de clave foránea. Verifica que todos los IDs existan.";
                }
                else if (errorMessage.Contains("IX_"))
                {
                    sqlError = "Error de índice único. Posible duplicado de datos.";
                }
                else if (errorMessage.Contains("Cannot insert"))
                {
                    sqlError = "Error al insertar datos. Verifica que todos los campos requeridos estén completos.";
                }
                else
                {
                    sqlError = errorMessage;
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al guardar en la base de datos",
                    code = "DB_ERROR",
                    sqlError = sqlError,
                    detail = errorMessage,
                    suggestion = "Verifica que los IDs de componente y falla existan en los catálogos"
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "Error interno del servidor",
                    code = "SERVER_ERROR",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        public class FallaConImagen
        {
            public string Unidad { get; set; } = string.Empty;
            public string Descripcion { get; set; } = string.Empty;
            public string? Comentario { get; set; }
            public string? ImagenBase64 { get; set; }  // ✅ La imagen de la evidencia
        }

        public class EquipoInfo
        {
            public string Icono { get; set; } = "🚛";
            public string Nombre { get; set; } = string.Empty;
        }
    }
}
