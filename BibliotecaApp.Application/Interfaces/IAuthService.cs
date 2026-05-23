using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;

namespace BibliotecaApp.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
}
