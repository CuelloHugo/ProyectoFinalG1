using Datos;
using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool success, string token, string message, UserResponseDto? userDto)> LoginAsync(LoginDto model);
        Task<(bool success, string message, Usuario? user)> RegisterClientAsync(RegisterDto model);
        Task<(bool success, string message, Usuario? user)> RegisterAnalystAsync(RegisterAnalystDto model);
    }
}
