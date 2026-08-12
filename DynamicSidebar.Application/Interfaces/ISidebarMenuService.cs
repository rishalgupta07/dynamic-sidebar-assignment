using DynamicSidebar.Application.DTOs;

namespace DynamicSidebar.Application.Interfaces;

public interface ISidebarMenuService
{
    Task<MenuResponseDto> CreateMenuAsync(CreateMenuDto dto);
    Task<MenuResponseDto> UpdateMenuAsync(int id, UpdateMenuDto dto);
    Task DeleteMenuAsync(int id);
    Task<List<MenuResponseDto>> GetFullTreeAsync();
    Task<List<MenuResponseDto>> GetUserTreeAsync(int userId, List<int> roleIds);
    Task AssignRoleAsync(int menuId, int roleId);
    Task AssignUserAsync(int menuId, int userId);
}
