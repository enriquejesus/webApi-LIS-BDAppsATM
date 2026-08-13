using ATM_WebApi_Intranet.BD_241.Context;
using ATM_WebApi_Intranet.BD_241.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ATM_WebApi_Intranet.DTOs;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InspeccionPerimetralController : Controller
    {
        private readonly Bd241Contex _context;

        public InspeccionPerimetralController(Bd241Contex context)
        {
            _context = context;
        }

        [HttpPost("InsertarInspeccion")]
        public async Task<IActionResult> InsertarInspeccion([FromBody] InspeccionRequestDto nuevaInspeccion)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Convertir fotos Base64 a byte[]
                byte[] frontalBytes = string.IsNullOrEmpty(nuevaInspeccion.FotoFrontal)
                    ? Array.Empty<byte>()
                    : Convert.FromBase64String(nuevaInspeccion.FotoFrontal);

                byte[] derBytes = string.IsNullOrEmpty(nuevaInspeccion.FotoLateralDerecha)
                    ? Array.Empty<byte>()
                    : Convert.FromBase64String(nuevaInspeccion.FotoLateralDerecha);

                byte[] izqBytes = string.IsNullOrEmpty(nuevaInspeccion.FotoLateralIzquierda)
                    ? Array.Empty<byte>()
                    : Convert.FromBase64String(nuevaInspeccion.FotoLateralIzquierda);

                byte[] traseraBytes = string.IsNullOrEmpty(nuevaInspeccion.FotoTrasera)
                    ? Array.Empty<byte>()
                    : Convert.FromBase64String(nuevaInspeccion.FotoTrasera);

                // 2. Crear la entidad de BD (cabecera)
                var inspeccion = new InspeccionesPerimetrale
                {
                    Unidad = nuevaInspeccion.Unidad ?? "",
                    NumeroResponsable = nuevaInspeccion.NumeroResponsable,
                    FotoFrontal = frontalBytes,
                    FotoLateralDerecha = derBytes,
                    FotoLateralIzquierda = izqBytes,
                    FotoTrasera = traseraBytes,
                    ComentarioGeneral = nuevaInspeccion.ComentarioGeneral ?? "",
                    FechaRegistro = nuevaInspeccion.FechaRegistro,
                    Finalizado = nuevaInspeccion.Finalizado
                };

                _context.InspeccionesPerimetrales.Add(inspeccion);
                await _context.SaveChangesAsync();

                // 3. Crear los detalles de fallas
                if (nuevaInspeccion.InspeccionDetallesFallas != null && nuevaInspeccion.InspeccionDetallesFallas.Any())
                {
                    var detalles = nuevaInspeccion.InspeccionDetallesFallas.Select(d => new InspeccionDetallesFalla
                    {
                        IdInspeccion = inspeccion.IdInspeccion,
                        TipoFalla = d.TipoFalla ?? "",
                        UbicacionParte = d.UbicacionParte ?? ""
                    }).ToList();

                    _context.InspeccionDetallesFallas.AddRange(detalles);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    idGenerado = inspeccion.IdInspeccion,
                    unidadRegistrada = inspeccion.Unidad
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                return StatusCode(500, new { 
                    message = "Error al guardar inspección", 
                    error = ex.Message                    
                });
            }
        }

        /// <summary>
        /// Valida si una unidad tiene una inspección pendiente (no finalizada)
        /// </summary>
        [HttpGet("ValidarInspeccionPendienteFallasReporte/{unidad}")]
        public async Task<IActionResult> ValidarInspeccionPendienteFallasReporte(string unidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(unidad))
                    return BadRequest(new { message = "Unidad no válida" });

                // Limpiar la entrada del usuario
                string unidadBusqueda = unidad.Trim().ToUpper();

                // Buscar inspección pendiente (Finalizado == false)
                var inspeccion = await _context.InspeccionesPerimetrales
                    .Where(i => i.Unidad != null && i.Unidad.Trim().ToUpper() == unidadBusqueda && i.Finalizado == false)
                    .OrderByDescending(i => i.FechaRegistro)
                    .FirstOrDefaultAsync();

                if (inspeccion == null)
                {
                    return Ok(new { pendiente = false });
                }

                return Ok(new
                {
                    pendiente = true,
                    idInspeccion = inspeccion.IdInspeccion,
                    unidadEncontrada = inspeccion.Unidad,
                    fechaRegistro = inspeccion.FechaRegistro
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al validar inspección", error = ex.Message });
            }
        }
    }
}
