using ATM_WebApi_Intranet.BD_241.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ATM_WebApi_Intranet.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CatalogosController : Controller
    {
        private readonly Bd241Contex _context;

        public CatalogosController(Bd241Contex context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todas las posiciones de falla
        /// </summary>
        [HttpGet("posiciones-fallas")]
        public async Task<IActionResult> GetPosicionesFallas()
        {
            try
            {
                var posiciones = await _context.PosicionesFallas
                    .Select(p => new PosicionesFallaDto
                    {
                        Id = p.Id,
                        DescFalla = p.DescFalla
                    })
                    .ToListAsync();

                return Ok(posiciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener posiciones de falla", error = ex.Message });
            }
        }

        /// Obtiene todas las opciones de falla
        /// </summary>
        [HttpGet("opciones-fallas")]
        public async Task<IActionResult> GetOpcionesFallas()
        {
            try
            {
                var opciones = await _context.OpcionesFallas
                    .Select(o => new OpcionesFallaDto
                    {
                        Id = o.Id,
                        FallaDescripcion = o.FallaDescripcion
                    })
                    .ToListAsync();

                return Ok(opciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener opciones de falla", error = ex.Message });
            }
        }
    }
}
