using DynamicSidebar.Application.DTOs;

namespace DynamicSidebar.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<List<RoleDto>> GetRolesAsync();
    Task<List<UserDto>> GetUsersAsync();
}
