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
    public class OpcionesMttoController : Controller
    {
        private readonly Bd241Contex _context;

        public OpcionesMttoController(Bd241Contex context)
        {
            _context = context;
        }

        // <summary>
        /// Obtiene todas las opciones principales de mantenimiento
        /// </summary>
        [HttpGet("principales")]
        public async Task<IActionResult> GetOpcionesPrincipales()
        {
            try
            {
                var opciones = await _context.OpcionesPrincipalesMttos
                    .Select(o => new OpcionPrincipalDto
                    {
                        Id = o.Id,
                        Opcion = o.Opcion ?? string.Empty
                    })
                    .ToListAsync();

                return Ok(opciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener opciones principales", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene todas las opciones secundarias de mantenimiento
        /// </summary>
        [HttpGet("secundarias")]
        public async Task<IActionResult> GetOpcionesSecundarias()
        {
            try
            {
                var opciones = await _context.OpcionesSecundariaMttos
                    .Select(o => new OpcionSecundariaDto
                    {
                        Id = o.Id,
                        Descripcion = o.Descripcion ?? string.Empty
                    })
                    .ToListAsync();

                return Ok(opciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener opciones secundarias", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene todas las opciones terciarias de mantenimiento
        /// </summary>
        [HttpGet("terciarias")]
        public async Task<IActionResult> GetOpcionesTerciarias()
        {
            try
            {
                var opciones = await _context.OpcionesTerciariaMttos
                    .Select(o => new OpcionTerciariaDto
                    {
                        Id = o.Id,
                        Opcion = o.Opcion ?? string.Empty
                    })
                    .ToListAsync();

                return Ok(opciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener opciones terciarias", error = ex.Message });
            }
        }
    }
}
