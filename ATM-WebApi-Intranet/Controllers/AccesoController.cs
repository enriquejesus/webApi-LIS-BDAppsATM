using ATM_WebApi_Intranet.DTOs;
using ATM_WebApi_Intranet.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATM_WebApi_Intranet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccesoController : Controller
    {
        private readonly IAuthService _authService;

        public AccesoController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrEmpty(request.Usuario) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { message = "Usuario y contraseña son requeridos." });

            var response = await _authService.AuthenticateAsync(request);

            if (!response.Success)
                return Unauthorized(new { message = response.Message });

            return Ok(response);
        }
    }
}

