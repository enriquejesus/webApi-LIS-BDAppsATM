using ATM_WebApi_Intranet.BD_241.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly Bd241Contex _context;

        public DashboardController(Bd241Contex context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene el conteo de unidades inspeccionadas por tipo (TR, TQ/TT/PC, DL) en un rango de fechas
        /// </summary>
        [HttpGet("UnidadesPorFechas")]
        public async Task<IActionResult> GetUnidadesPorFechas(
            [FromQuery] string fechaInicio,
            [FromQuery] string fechaFin)
        {
            try
            {
                if (!DateTime.TryParse(fechaInicio, out DateTime dInicio) ||
                    !DateTime.TryParse(fechaFin, out DateTime dFin))
                {
                    return BadRequest(new { message = "Formato de fecha no válido." });
                }

                // Ajustar fecha fin al final del día
                DateTime dFinAjustada = dFin.Date.AddDays(1).AddTicks(-1);

                var consulta = _context.InspeccionesPerimetrales
                    .Where(i => i.FechaRegistro >= dInicio.Date && i.FechaRegistro <= dFinAjustada);

                var totalTR = await consulta.CountAsync(i => i.Unidad != null && i.Unidad.ToUpper().StartsWith("TR"));
                var totalTQ = await consulta.CountAsync(i => i.Unidad != null && (
                    i.Unidad.ToUpper().StartsWith("TQ") ||
                    i.Unidad.ToUpper().StartsWith("TT") ||
                    i.Unidad.ToUpper().StartsWith("PC")));
                var totalDL = await consulta.CountAsync(i => i.Unidad != null && i.Unidad.ToUpper().StartsWith("DL"));
                var totalGeneral = await consulta.CountAsync();

                var reporte = new
                {
                    totalTR = totalTR,
                    totalTQ = totalTQ,
                    totalDL = totalDL,
                    totalGeneral = totalGeneral,
                    rangoConsultado = $"{dInicio:dd/MM/yyyy} - {dFin:dd/MM/yyyy}"
                };

                return Ok(reporte);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener unidades por fechas", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene el detalle de inspecciones por tipo de unidad (TR, TQ/TT/PC, DL)
        /// </summary>
        [HttpGet("detallePorTipoUnidad")]
        public async Task<IActionResult> GetDetallePorTipoUnidad(
            [FromQuery] int opcion,
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin)
        {
            try
            {
                // Validar opción
                if (opcion < 1 || opcion > 3)
                {
                    return BadRequest(new { message = "Opción no válida. Opciones: 1 (TR), 2 (TQ/TT/PC), 3 (DL)" });
                }

                // Ajustar fechas
                DateTime inicio = fechaInicio?.Date ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime fin = fechaFin?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Now.Date.AddDays(1).AddTicks(-1);

                // Consulta base
                var query = _context.InspeccionesPerimetrales
                    .Where(i => i.FechaRegistro >= inicio && i.FechaRegistro <= fin);

                // Filtrar por tipo de unidad según opción
                switch (opcion)
                {
                    case 1: // Tractores (TR)
                        query = query.Where(i => i.Unidad != null && i.Unidad.StartsWith("TR"));
                        break;
                    case 2: // Tanques (TQ, TT, PC)
                        query = query.Where(i => i.Unidad != null && (
                            i.Unidad.StartsWith("TQ") ||
                            i.Unidad.StartsWith("TT") ||
                            i.Unidad.StartsWith("PC")));
                        break;
                    case 3: // Dollies (DL)
                        query = query.Where(i => i.Unidad != null && i.Unidad.StartsWith("DL"));
                        break;
                }

                // Proyección de resultados
                var resultados = await query
                    .OrderByDescending(i => i.FechaRegistro)
                    .Select(i => new
                    {
                        idInspeccion = i.IdInspeccion,
                        numeroResponsable = i.NumeroResponsable,
                        unidad = i.Unidad ?? "N/A",
                        fechaRegistro = i.FechaRegistro,
                        comentarioGeneral = i.ComentarioGeneral ?? "Sin comentarios",
                        estadoFinalizado = i.Finalizado ? "SÍ" : "NO"
                    })
                    .ToListAsync();

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener detalle de unidades", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene las fotos de una inspección específica por ID
        /// </summary>
        [HttpGet("fotosPorInspeccion")]
        public async Task<IActionResult> GetFotosPorInspeccion([FromQuery] int idInspeccion)
        {
            try
            {
                if (idInspeccion <= 0)
                {
                    return BadRequest(new { message = "ID de inspección no válido" });
                }

                // Traer solo las imágenes de la BD
                var inspeccion = await _context.InspeccionesPerimetrales
                    .Where(i => i.IdInspeccion == idInspeccion)
                    .Select(i => new
                    {
                        i.FotoFrontal,
                        i.FotoLateralDerecha,
                        i.FotoLateralIzquierda,
                        i.FotoTrasera
                    })
                    .FirstOrDefaultAsync();

                if (inspeccion == null)
                {
                    return NotFound(new { message = "No se encontró la inspección" });
                }

                // Convertir byte[] a Base64
                var resultado = new
                {
                    fotoFrontal = inspeccion.FotoFrontal != null ? Convert.ToBase64String(inspeccion.FotoFrontal) : null,
                    fotoLateralDerecha = inspeccion.FotoLateralDerecha != null ? Convert.ToBase64String(inspeccion.FotoLateralDerecha) : null,
                    fotoLateralIzquierda = inspeccion.FotoLateralIzquierda != null ? Convert.ToBase64String(inspeccion.FotoLateralIzquierda) : null,
                    fotoTrasera = inspeccion.FotoTrasera != null ? Convert.ToBase64String(inspeccion.FotoTrasera) : null
                };

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener fotos de la inspección", error = ex.Message });
            }
        }
    }
}
