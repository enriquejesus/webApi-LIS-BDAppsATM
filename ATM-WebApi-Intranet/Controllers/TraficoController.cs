using ATM_WebApi_Intranet.BD_LIS.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TraficoController : Controller
    {
        private readonly BdLisContext _context;

        public TraficoController(BdLisContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene el listado de operadores activos (TipoEmpleado = "O")
        /// </summary>
        [HttpGet("listadoOperadores")]
        public async Task<IActionResult> GetListadoOperadores()
        {
            try
            {
                var operadores = await _context.PersonalPersonals
                    .Where(l => l.Estado == "A" && l.TipoEmpleado == "O")
                    .Select(l => new { nombre = l.Nombre })
                    .ToListAsync();

                return Ok(operadores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener operadores", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene el último viaje de una unidad
        /// </summary>
        [HttpGet("ultimoViajeUnidad")]
        public async Task<IActionResult> GetUltimoViajeUnidad([FromQuery] string idUnidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idUnidad))
                {
                    return BadRequest(new { message = "El ID de unidad no puede estar vacío" });
                }

                var resultado = await (
                    from tv in _context.TraficoViajes
                    join pp in _context.PersonalPersonals on tv.IdPersonal equals pp.IdPersonal
                    join tr in _context.TraficoRuta on tv.IdRuta equals tr.IdRuta
                    join tg in _context.TraficoGuia on tv.NoViaje equals tg.NoViaje
                    join tc in _context.TraficoClientes on tg.IdCliente equals tc.IdCliente
                    join trg in _context.TraficoRenglonGuia on tg.NoGuia equals trg.NoGuia
                    join dbsv in _context.DespBitacorastatusviajes on tv.NoViaje equals dbsv.NoViaje
                    join dsv in _context.DespStatusviajes on dbsv.IdStatusviaje equals dsv.IdStatusviaje
                    where tv.IdUnidad == idUnidad && tv.StatusViaje != "B"
                    orderby tv.NoViaje descending, dbsv.FIniStatus descending, tg.NoGuia descending
                    select new
                    {
                        NoViaje = tv.NoViaje,
                        IdConfiguracionviaje = tv.IdConfiguracionviaje,
                        IdPersonal = tv.IdPersonal,
                        Nombre = pp.Nombre,
                        IdRuta = tv.IdRuta,
                        DescRuta = tr.DescRuta,
                        IdUnidad = tv.IdUnidad,
                        IdRemolque1 = tv.IdRemolque1,
                        IdDolly = tv.IdDolly,
                        IdRemolque2 = tv.IdRemolque2,
                        IdCliente = tg.IdCliente,
                        NombreCliente = tc.Nombre,
                        DescripcionProducto = trg.DescripcionProducto,
                        IdStatusviaje = dbsv.IdStatusviaje,
                        NombreStatusViaje = dsv.NombreStatusViaje,
                        FIniStatus = dbsv.FIniStatus
                    })
                    .FirstOrDefaultAsync();

                if (resultado == null)
                {
                    return NotFound(new { message = $"No se encontraron datos para la unidad {idUnidad}" });
                }

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener último viaje", error = ex.Message });
            }
        }
    }
}
