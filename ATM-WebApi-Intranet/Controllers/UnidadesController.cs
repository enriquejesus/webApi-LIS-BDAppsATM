using ATM_WebApi_Intranet.BD_LIS.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ATM_WebApi_Intranet.DTOs;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UnidadesController : Controller
    {
        private readonly BdLisContext _context;

        public UnidadesController(BdLisContext context)
        {
            _context = context;
        }

        [HttpGet("listado")]
        public async Task<IActionResult> GetUnidades()
        {

            try
            {
                // Prefijos a filtrar
                var prefijos = new[] { "TR", "TQ", "TT", "DL", "PC" };

                // Obtener unidades desde BD_LIS filtrando por prefijos
                var unidadesDb = await _context.MttoUnidades
                    .Where(u => u.Estatus == "A")
                    .Where(u => prefijos.Any(p => u.IdUnidad.StartsWith(p)))
                    .Select(u => new UnidadDTo
                    {
                        IdUnidad = u.IdUnidad
                    })
                    .ToListAsync();

                // Asignar número secuencial
                for (int i = 0; i < unidadesDb.Count; i++)
                {
                    unidadesDb[i].Numero = i + 1;
                }

                return Ok(unidadesDb);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener unidades", error = ex.Message });
            }
        }
        /// <summary>
        /// Obtiene el conteo de unidades por tipo (TR, TQ/TT/PC, DL)
        /// </summary>
        [HttpGet("conteo-unidades")]
        public async Task<IActionResult> GetConteoUnidades()
        {
            try
            {
                // Conteo TR
                var trCount = await _context.MttoUnidades
                    .Where(u => u.Estatus == "A" && u.IdUnidad != null && u.IdUnidad.StartsWith("TR"))
                    .CountAsync();

                // Conteo TQ, TT, PC
                var tqTtPcCount = await _context.MttoUnidades
                    .Where(u => u.Estatus == "A" && u.IdUnidad != null &&
                        (u.IdUnidad.StartsWith("TQ") ||
                         u.IdUnidad.StartsWith("TT") ||
                         u.IdUnidad.StartsWith("PC")))
                    .CountAsync();

                // Conteo DL
                var dlCount = await _context.MttoUnidades
                    .Where(u => u.Estatus == "A" && u.IdUnidad != null && u.IdUnidad.StartsWith("DL"))
                    .CountAsync();

                var totalGeneral = trCount + tqTtPcCount + dlCount;

                return Ok(new ConteoUnidadesDto
                {
                    TrCount = trCount,
                    TqTtPcCount = tqTtPcCount,
                    DlCount = dlCount,
                    TotalGeneral = totalGeneral
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener conteo de unidades", error = ex.Message });
            }
        }
    }
}
