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
    public class MantenimientoController : Controller
    {
        private readonly Bd241Contex _context;

        public MantenimientoController(Bd241Contex context)
        {
            _context = context;
        }

        /// <summary>
        /// Registra un nuevo movimiento de mantenimiento
        /// </summary>
        [HttpPost("InsertarRegistroActualizacion")]
        public async Task<IActionResult> InsertarRegistroActualizacion([FromBody] RegistroCreateDTO registroDto)
        {
            try
            {
                // 1. Convertir Base64 a byte[] si existe
                byte[]? imgBytes = null;
                if (!string.IsNullOrEmpty(registroDto.ImgReferencia1))
                {
                    imgBytes = Convert.FromBase64String(registroDto.ImgReferencia1);
                }

                // 2. Crear la entidad de BD
                var registro = new RegistrosMtto
                {
                    IdOpcionPrincipal = registroDto.IdOpcionPrincipal,
                    IdOpcionSecundaria = registroDto.IdOpcionSecundaria,
                    IdOpcionTerciaria = registroDto.IdOpcionTerciaria,
                    Unidad = registroDto.Unidad,
                    CambioEstatus = registroDto.CambioEstatus,
                    Comentario = registroDto.Comentario,
                    Usuario = registroDto.Usuario,
                    ImgReferencia1 = imgBytes,
                    FechaAcambio = registroDto.FechaAcambio,
                    IdInspeccion = registroDto.IdInspeccion,
                    FechaRegistro = DateTime.Now
                };

                // 3. Guardar en BD
                _context.RegistrosMttos.Add(registro);
                await _context.SaveChangesAsync();

                // 4. Devolver respuesta exitosa
                return Ok(new
                {
                    success = true,
                    idGenerado = registro.IdRegistro,
                    mensaje = "Registro guardado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al guardar el registro",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Obtiene un registro por ID (opcional, para el CreatedAtAction)
        /// </summary>
        [HttpGet("GetRegistro/{id}")]
        public async Task<IActionResult> GetRegistro(int id)
        {
            var registro = await _context.RegistrosMttos.FindAsync(id);
            if (registro == null)
                return NotFound(new { message = "Registro no encontrado" });

            return Ok(registro);
        }

        /// <summary>
        /// Obtiene los registros de mantenimiento por unidad (con paginación)
        /// </summary>
        [HttpGet("MovimientosHistoricosPorUnidad/{unidad}")]
        public async Task<IActionResult> GetMovimientosHistoricosPorUnidad(
            string unidad,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanio = 3)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(unidad))
                    return BadRequest(new { message = "La unidad no puede estar vacía" });

                string unidadBusqueda = unidad.Trim().ToUpper();

                var query = _context.RegistrosMttos
                    .Where(r => r.Unidad != null && r.Unidad.Trim().ToUpper() == unidadBusqueda)
                    .OrderByDescending(r => r.FechaRegistro);

                var total = await query.CountAsync();

                var registros = await query
                    .Skip((pagina - 1) * tamanio)
                    .Take(tamanio)
                    .Select(r => new RegistroResumenDTO
                    {
                        IdRegistro = r.IdRegistro,
                        Unidad = r.Unidad ?? string.Empty,
                        CambioEstatus = r.CambioEstatus ?? string.Empty,
                        FechaRegistro = r.FechaRegistro,
                        OpcionTerciariaNombre = r.IdOpcionTerciariaNavigation != null ? r.IdOpcionTerciariaNavigation.Opcion : string.Empty,
                        ImgReferencia1 = r.ImgReferencia1 != null ? Convert.ToBase64String(r.ImgReferencia1) : null,
                        ImgReferencia2 = r.ImgReferencia2 != null ? Convert.ToBase64String(r.ImgReferencia2) : null,
                        Comentario = r.Comentario ?? string.Empty,
                        ODM = r.Odm ?? 0
                    })
                    .ToListAsync();

                return Ok(new { total, pagina, tamanio, registros });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener registros", error = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza el campo ODM y la imagen de evidencia de cierre de un registro
        /// </summary>
        [HttpPut("ActualizarRegistro")]
        public async Task<IActionResult> ActualizarRegistro([FromBody] ActualizarRegistroDto request)
        {
            try
            {
                if (request == null || request.IdRegistro <= 0)
                {
                    return BadRequest(new { message = "ID de registro no válido" });
                }

                // Buscar el registro
                var registro = await _context.RegistrosMttos
                    .FirstOrDefaultAsync(r => r.IdRegistro == request.IdRegistro);

                if (registro == null)
                {
                    return NotFound(new { message = "Registro no encontrado" });
                }

                // ✅ CAMBIAR ESTATUS A "Terminado" SIEMPRE
                registro.CambioEstatus = "Terminado";

                // Actualizar ODM
                registro.Odm = request.Odm;

                // Convertir Base64 a byte[] si se proporcionó imagen
                if (!string.IsNullOrEmpty(request.ImagenBase64))
                {
                    try
                    {
                        registro.ImgReferencia2 = Convert.FromBase64String(request.ImagenBase64);
                        registro.FechaImg2Ingreso = DateTime.Now;
                    }
                    catch (FormatException)
                    {
                        return BadRequest(new { message = "Formato de imagen Base64 inválido" });
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Registro actualizado correctamente",
                    idRegistro = registro.IdRegistro,
                    odmActualizado = registro.Odm,
                    estatus = registro.CambioEstatus  // ← Devuelve el nuevo estatus
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar registro", error = ex.Message });
            }
        }
    }
}
