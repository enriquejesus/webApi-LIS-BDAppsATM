using ATM_WebApi_Intranet.BD_241.Context;
using ATM_WebApi_Intranet.BD_241.Models;
using ATM_WebApi_Intranet.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MovimientoMantenimientoController : Controller
    {
        private readonly Bd241Contex _context;

        public MovimientoMantenimientoController(Bd241Contex context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene la lista de movimientos pendientes de validación de Mantenimiento
        /// (Movimientos en estado EN_VALIDACION_TRAFICO)
        /// </summary>
        [HttpGet("Pendientes")]
        public async Task<IActionResult> GetMovimientosPendientes()
        {
            try
            {
                // Buscar el estatus "EN_VALIDACION_TRAFICO"
                var estatusTrafico = await _context.CatEstatusMovimientos
                    .FirstOrDefaultAsync(e => e.NombreEstatus == "EN_VALIDACION_TRAFICO");

                if (estatusTrafico == null)
                {
                    return Ok(new
                    {
                        success = true,
                        movimientos = new List<object>(),
                        total = 0,
                        message = "No se encontró el estatus EN_VALIDACION_TRAFICO en el catálogo"
                    });
                }

                // Obtener movimientos en estado EN_VALIDACION_TRAFICO
                // que NO tengan registro en MovimientoMantenimientos
                var movimientos = await _context.MovimientosPatios
                    .Where(m => m.IdEstatusActual == estatusTrafico.IdEstatus)
                    .Include(m => m.Equipos)
                    .Include(m => m.Fallas)
                    .Include(m => m.EstatusActualNavigation)
                    .Include(m => m.ValidacionTrafico)
                    .OrderByDescending(m => m.FechaRegistro)
                    .Select(m => new
                    {
                        m.IdMovimiento,
                        m.FechaRegistro,
                        m.Configuracion,
                        m.Operador,
                        m.Ruta,
                        m.Cliente,
                        m.Producto,
                        m.Cargado,
                        m.TipoMovimiento,
                        TotalEquipos = m.Equipos.Count,
                        TotalFallas = m.Fallas.Count,
                        Unidad = m.Equipos.FirstOrDefault() != null ? m.Equipos.First().IdUnidad : "",
                        Estatus = m.EstatusActualNavigation != null ? m.EstatusActualNavigation.NombreEstatus : "EN_VALIDACION_TRAFICO",
                        IncidenteConocido = m.ValidacionTrafico != null ? m.ValidacionTrafico.IncidenteConocido : false,
                        NombrePersonalTrafico = m.ValidacionTrafico != null ? m.ValidacionTrafico.NombrePersonalTrafico : ""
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
        /// Obtiene los detalles de un movimiento para Mantenimiento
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

                // Verificar que el movimiento esté en estado "EN_VALIDACION_TRAFICO" (ya fue validado por Tráfico)
                if (movimiento.EstatusActualNavigation?.NombreEstatus != "EN_VALIDACION_TRAFICO")
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"El movimiento está en estado '{movimiento.EstatusActualNavigation?.NombreEstatus ?? "DESCONOCIDO"}'. Solo se pueden procesar movimientos que hayan pasado por validación de Tráfico."
                    });
                }

                // Verificar que no haya sido procesado por Mantenimiento previamente
                var mantenimientoExistente = await _context.MovimientoMantenimientos
                    .FirstOrDefaultAsync(m => m.IdMovimiento == idMovimiento);

                if (mantenimientoExistente != null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Este movimiento ya ha sido procesado por Mantenimiento"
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
        /// Procesa el mantenimiento de un movimiento
        /// </summary>
        [HttpPost("Procesar")]
        public async Task<IActionResult> ProcesarMantenimiento([FromBody] MantenimientoRequestDTO request)
        {
            // ============================================================
            // 1. VALIDACIONES INICIALES
            // ============================================================

            if (request.IdMovimiento <= 0)
            {
                return BadRequest(new { success = false, message = "El ID del movimiento es requerido." });
            }

            if (request.IdOpcionMantenimiento <= 0)
            {
                return BadRequest(new { success = false, message = "La opción de mantenimiento es requerida." });
            }

            if (request.IdPersonalMantenimiento <= 0)
            {
                return BadRequest(new { success = false, message = "El ID del personal de Mantenimiento es requerido." });
            }

            if (string.IsNullOrEmpty(request.NombrePersonalMantenimiento))
            {
                return BadRequest(new { success = false, message = "El nombre del personal de Mantenimiento es requerido." });
            }

            // Validar que el costo total sea mayor a 0
            if (request.CostoTotal <= 0)
            {
                return BadRequest(new { success = false, message = "El costo total debe ser mayor a 0." });
            }

            // ============================================================
            // 2. TRANZACCIÓN
            // ============================================================
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 2.1 Obtener el movimiento
                var movimiento = await _context.MovimientosPatios
                    .Include(m => m.EstatusActualNavigation)
                    .Include(m => m.Costos)
                    .FirstOrDefaultAsync(m => m.IdMovimiento == request.IdMovimiento);

                if (movimiento == null)
                {
                    return NotFound(new { success = false, message = "Movimiento no encontrado" });
                }

                // 2.2 Verificar que el movimiento esté en estado "EN_VALIDACION_TRAFICO"
                if (movimiento.EstatusActualNavigation?.NombreEstatus != "EN_VALIDACION_TRAFICO")
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"El movimiento está en estado '{movimiento.EstatusActualNavigation?.NombreEstatus ?? "DESCONOCIDO"}'. Solo se pueden procesar movimientos que hayan pasado por validación de Tráfico."
                    });
                }

                // 2.3 Verificar que no haya sido procesado por Mantenimiento previamente
                var mantenimientoExistente = await _context.MovimientoMantenimientos
                    .FirstOrDefaultAsync(m => m.IdMovimiento == request.IdMovimiento);

                if (mantenimientoExistente != null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Este movimiento ya ha sido procesado por Mantenimiento"
                    });
                }

                // ============================================================
                // 3. OBTENER EL NUEVO ESTATUS
                // ============================================================
                string nuevoEstatusNombre = "EN_MANTENIMIENTO";
                var estatusMantenimiento = await _context.CatEstatusMovimientos
                    .FirstOrDefaultAsync(e => e.NombreEstatus == nuevoEstatusNombre);

                if (estatusMantenimiento == null)
                {
                    return StatusCode(500, new { success = false, message = $"No se encontró el estatus '{nuevoEstatusNombre}' en el catálogo." });
                }

                // ============================================================
                // 4. GUARDAR EL REGISTRO DE MANTENIMIENTO
                // ============================================================
                var mantenimiento = new MovimientoMantenimiento
                {
                    IdMovimiento = request.IdMovimiento,
                    IdOpcionMantenimiento = request.IdOpcionMantenimiento,
                    Comentario = request.Comentario,
                    CostoPieza = request.CostoPieza,
                    AtribuibleOperacion = request.AtribuibleOperacion,
                    CostoTotal = request.CostoTotal,
                    FechaMantenimiento = DateTime.Now,
                    IdPersonalMantenimiento = request.IdPersonalMantenimiento,
                    NombrePersonalMantenimiento = request.NombrePersonalMantenimiento
                };

                _context.MovimientoMantenimientos.Add(mantenimiento);

                // ============================================================
                // 5. GUARDAR LOS COSTOS DEL MOVIMIENTO
                // ============================================================
                decimal costoOperacional = request.AtribuibleOperacion ? request.CostoTotal : 0;
                decimal costoOperador = !request.AtribuibleOperacion ? request.CostoTotal : 0;

                var costos = new MovimientoCostos
                {
                    IdMovimiento = request.IdMovimiento,
                    CostoMantenimientoPiezas = request.CostoPieza,
                    CostoManoObra = request.CostoTotal - request.CostoPieza,
                    CostoSeguro = 0,
                    CostoOperacional = costoOperacional,
                    CostoOperador = costoOperador,
                    Subtotal = request.CostoTotal,
                    Iva = 0,
                    TotalGeneral = request.CostoTotal,
                    ParcialmenteLiquidado = false,
                    TotalmenteLiquidado = false,
                    SaldoPendiente = request.CostoTotal,
                    MontoPagado = 0
                };

                _context.MovimientoCostos.Add(costos);

                // ============================================================
                // 6. ACTUALIZAR EL MOVIMIENTO PRINCIPAL
                // ============================================================
                var estatusAnteriorId = movimiento.IdEstatusActual;

                movimiento.IdEstatusActual = estatusMantenimiento.IdEstatus;
                movimiento.FechaEstatusActual = DateTime.Now;
                movimiento.TotalCostoAcumulado += request.CostoTotal;
                movimiento.SaldoPendiente += request.CostoTotal;

                // ============================================================
                // 7. REGISTRAR EN LA BITÁCORA
                // ============================================================
                var bitacora = new MovimientoBitacora
                {
                    IdMovimiento = request.IdMovimiento,
                    IdEstatusAnterior = estatusAnteriorId,
                    IdEstatusNuevo = estatusMantenimiento.IdEstatus,
                    IdPersonalResponsable = request.IdPersonalMantenimiento,
                    NombrePersonalResponsable = request.NombrePersonalMantenimiento,
                    FechaCambio = DateTime.Now,
                    Comentario = $"Mantenimiento procesado. Costo total: ${request.CostoTotal:N2}. {(request.AtribuibleOperacion ? "Atribuible a operación." : "Cobro a operador.")}",
                    Motivo = request.Comentario ?? "Procesamiento de mantenimiento",
                    DatosAdicionalesJson = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        request.IdOpcionMantenimiento,
                        request.CostoPieza,
                        request.CostoTotal,
                        request.AtribuibleOperacion
                    })
                };

                _context.MovimientoBitacoras.Add(bitacora);

                // ============================================================
                // 8. GUARDAR TODO
                // ============================================================
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // ============================================================
                // 9. RESPUESTA
                // ============================================================
                string siguientePaso = "EN_RH";
                string mensajeSiguiente = "Pasa a Recursos Humanos para gestión de descuento";

                if (request.AtribuibleOperacion && request.CostoTotal <= 1000)
                {
                    siguientePaso = "EN_LIQUIDACIONES";
                    mensajeSiguiente = "Costo menor a $1,000. Pasa directamente a Liquidaciones.";
                }

                if (request.AtribuibleOperacion && request.CostoTotal > 5000)
                {
                    siguientePaso = "EN_SEGURO";
                    mensajeSiguiente = "Costo superior a $5,000. Requiere validación de Seguro.";
                }

                return Ok(new
                {
                    success = true,
                    message = "Mantenimiento procesado correctamente",
                    idMovimiento = request.IdMovimiento,
                    idMantenimiento = mantenimiento.IdMantenimiento,
                    idCosto = costos.IdCosto,
                    costoTotal = request.CostoTotal,
                    atribuibleOperacion = request.AtribuibleOperacion,
                    nuevoEstatus = estatusMantenimiento.NombreEstatus,
                    siguientePaso = siguientePaso,
                    mensajeSiguiente = mensajeSiguiente
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { success = false, error = $"Error interno: {ex.Message}" });
            }
        }

        /// <summary>
        /// Obtiene el historial de mantenimiento de un movimiento
        /// </summary>
        [HttpGet("Historial/{idMovimiento}")]
        public async Task<IActionResult> GetHistorialMantenimiento(int idMovimiento)
        {
            try
            {
                var mantenimiento = await _context.MovimientoMantenimientos
                    .FirstOrDefaultAsync(m => m.IdMovimiento == idMovimiento);

                if (mantenimiento == null)
                {
                    return Ok(new
                    {
                        success = true,
                        procesado = false,
                        message = "Este movimiento no ha sido procesado por Mantenimiento"
                    });
                }

                var costos = await _context.MovimientoCostos
                    .FirstOrDefaultAsync(c => c.IdMovimiento == idMovimiento);

                return Ok(new
                {
                    success = true,
                    procesado = true,
                    mantenimiento = new
                    {
                        mantenimiento.IdMantenimiento,
                        mantenimiento.IdOpcionMantenimiento,
                        mantenimiento.Comentario,
                        mantenimiento.CostoPieza,
                        mantenimiento.AtribuibleOperacion,
                        mantenimiento.CostoTotal,
                        mantenimiento.FechaMantenimiento,
                        mantenimiento.NombrePersonalMantenimiento
                    },
                    costos = costos != null ? new
                    {
                        costos.IdCosto,
                        costos.CostoMantenimientoPiezas,
                        costos.CostoManoObra,
                        costos.CostoOperacional,
                        costos.CostoOperador,
                        costos.Subtotal,
                        costos.TotalGeneral,
                        costos.SaldoPendiente
                    } : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Error interno: {ex.Message}" });
            }
        }

        /// <summary>
        /// Obtiene las opciones de mantenimiento disponibles (catálogo)
        /// </summary>
        [HttpGet("Opciones")]
        public async Task<IActionResult> GetOpcionesMantenimiento()
        {
            try
            {
                var opciones = new List<object>
                {
                    new { Id = 1, Nombre = "Reparación mecánica" },
                    new { Id = 2, Nombre = "Reparación eléctrica" },
                    new { Id = 3, Nombre = "Cambio de pieza" },
                    new { Id = 4, Nombre = "Soldadura" },
                    new { Id = 5, Nombre = "Pintura" },
                    new { Id = 6, Nombre = "Mantenimiento preventivo" },
                    new { Id = 7, Nombre = "Otro" }
                };

                return Ok(new { success = true, opciones });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Error interno: {ex.Message}" });
            }
        }
    }
}