using ATM_WebApi_Intranet.DTOs;

namespace ATM_WebApi_Intranet.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> AuthenticateAsync(LoginRequestDto loginRequest);
    }
}
