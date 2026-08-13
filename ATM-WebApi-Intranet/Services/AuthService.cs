using ATM_WebApi_Intranet.BD_LIS.Context;
using ATM_WebApi_Intranet.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.Services
{
    public class AuthService : IAuthService
    {
        private readonly BdLisContext _context;
        private readonly IConfiguration _configuration;


        public AuthService(BdLisContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<LoginResponseDto> AuthenticateAsync(LoginRequestDto loginRequest)
        {
            // 1. Buscar usuario activo por IdUsuario (asumiendo que la propiedad se llama IdUsuario)
            var usuario = await _context.SeguridadUsuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == loginRequest.Usuario && u.Status == "A");

            if (usuario == null)
                return new LoginResponseDto { Success = false, Message = "Usuario no existe o está inactivo." };

            // 2. Validar contraseña en texto plano
            if (usuario.Password != loginRequest.Password)
                return new LoginResponseDto { Success = false, Message = "Contraseña incorrecta." };

            // 3. Obtener información completa (Personal y Categoría)
            var info = await (from s in _context.SeguridadUsuarios
                              join p in _context.PersonalPersonals on s.IdPersonal equals p.IdPersonal
                              join c in _context.PersonalCatalogoCategoria on p.IdCategoria equals c.IdCategoria
                              where s.IdUsuario == loginRequest.Usuario
                              select new InformacionCompletaCLS
                              {
                                  IdPersonal = p.IdPersonal,
                                  IdGrupo = s.IdGrupo,
                                  Nombre = p.Nombre,
                                  Email = p.Email,
                                  IdCategoria = p.IdCategoria,
                                  Descripcion = c.Descripcion,
                                  FotoPersonal = p.FotoPersonal,
                                  FirmaPersonal = p.FirmaPersonal
                              }).FirstOrDefaultAsync();

            // 4. Generar token JWT
            var token = GenerarTokenJWT(loginRequest.Usuario, usuario.IdPersonal.ToString()!);

            return new LoginResponseDto
            {
                Success = true,
                Token = token,
                Message = "Autenticación exitosa",
                UserInfo = info
            };
        }
        private string GenerarTokenJWT(string usuario, string idPersonal)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario),
                new Claim("IdPersonal", idPersonal),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"])),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
