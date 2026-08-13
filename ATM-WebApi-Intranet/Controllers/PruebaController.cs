using ATM_WebApi_Intranet.BD_241.Context;
using ATM_WebApi_Intranet.BD_LIS.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PruebaController : ControllerBase
    {
        private readonly Bd241Contex _context241;
        private readonly BdLisContext _contextLis;

        public PruebaController(Bd241Contex context241, BdLisContext contextLis)
        {
            _context241 = context241;
            _contextLis = contextLis;
        }

        // GET: api/prueba/bd241
        [HttpGet("bd241")]
        public async Task<IActionResult> GetFromBd241()
        {
            try
            {
                // Consulta simple que siempre devuelve una fila
                var sql = "SELECT 1 AS Value";
                var resultado = await _context241.Database
                    .SqlQueryRaw<SimpleResult>(sql)
                    .ToListAsync();

                return Ok(new { fuente = "BD_241", conexionExitosa = resultado.Any(), resultado });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error en BD_241: {ex.Message}");
            }
        }

        // GET: api/prueba/bdlis
        [HttpGet("bdlis")]
        public async Task<IActionResult> GetFromBdLis()
        {
            try
            {
                var sql = "SELECT 1 AS Value";
                var resultado = await _contextLis.Database
                    .SqlQueryRaw<SimpleResult>(sql)
                    .ToListAsync();

                return Ok(new { fuente = "BD_LIS", conexionExitosa = resultado.Any(), resultado });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error en BD_LIS: {ex.Message}");
            }
        }

        // GET: api/prueba/combinado
        [HttpGet("combinado")]
        public async Task<IActionResult> GetCombinado()
        {
            try
            {
                var sql = "SELECT 1 AS Value";
                var tarea241 = _context241.Database.SqlQueryRaw<SimpleResult>(sql).ToListAsync();
                var tareaLis = _contextLis.Database.SqlQueryRaw<SimpleResult>(sql).ToListAsync();
                await Task.WhenAll(tarea241, tareaLis);

                return Ok(new
                {
                    bd241 = new { exitoso = tarea241.Result.Any(), resultado = tarea241.Result },
                    bdlis = new { exitoso = tareaLis.Result.Any(), resultado = tareaLis.Result }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error combinado: {ex.Message}");
            }
        }
    }
}

// Define la clase SimpleResult en el mismo archivo o en otro lugar accesible
public class SimpleResult
{
    public int Value { get; set; }
}