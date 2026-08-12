using DynamicSidebar.Application.DTOs;
using DynamicSidebar.Application.Interfaces;
using DynamicSidebar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicSidebar.Application.Services;

public class SidebarMenuService : ISidebarMenuService
{
    private readonly IApplicationDbContext _context;

    public SidebarMenuService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MenuResponseDto> CreateMenuAsync(CreateMenuDto dto)
    {
        // Business Rule: Duplicate labels under same parent not allowed
        var duplicateExists = await _context.SidebarMenus
            .AnyAsync(m => m.Label == dto.Label && m.ParentId == dto.ParentId && m.IsActive);
        if (duplicateExists)
            throw new InvalidOperationException($"A menu with label '{dto.Label}' already exists under the same parent.");

        // Business Rule: Child menu path is required
        if (dto.ParentId.HasValue && string.IsNullOrWhiteSpace(dto.Path))
            throw new InvalidOperationException("Path is required for child menus.");

        var menu = new SidebarMenu
        {
            Label = dto.Label,
            Path = dto.Path,
            Icon = dto.Icon,
            ParentId = dto.ParentId,
            OrderNo = dto.OrderNo,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.SidebarMenus.Add(menu);
        await _context.SaveChangesAsync();
        return MapToDto(menu, new List<MenuResponseDto>());
    }

    public async Task<MenuResponseDto> UpdateMenuAsync(int id, UpdateMenuDto dto)
    {
        var menu = await _context.SidebarMenus.FindAsync(id)
            ?? throw new KeyNotFoundException($"Menu with ID {id} not found.");

        // Business Rule: Duplicate labels under same parent not allowed (excluding self)
        var duplicateExists = await _context.SidebarMenus
            .AnyAsync(m => m.Label == dto.Label && m.ParentId == dto.ParentId && m.Id != id && m.IsActive);
        if (duplicateExists)
            throw new InvalidOperationException($"A menu with label '{dto.Label}' already exists under the same parent.");

        // Business Rule: Child menu path is required
        if (dto.ParentId.HasValue && string.IsNullOrWhiteSpace(dto.Path))
            throw new InvalidOperationException("Path is required for child menus.");

        menu.Label = dto.Label;
        menu.Path = dto.Path;
        menu.Icon = dto.Icon;
        menu.ParentId = dto.ParentId;
        menu.OrderNo = dto.OrderNo;
        menu.IsActive = dto.IsActive;
        menu.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(menu, new List<MenuResponseDto>());
    }

    public async Task DeleteMenuAsync(int id)
    {
        var menu = await _context.SidebarMenus.FindAsync(id)
            ?? throw new KeyNotFoundException($"Menu with ID {id} not found.");

        // Business Rule: Do not allow deleting a menu with active children
        var hasChildren = await _context.SidebarMenus.AnyAsync(m => m.ParentId == id && m.IsActive);
        if (hasChildren)
            throw new InvalidOperationException("Cannot delete a menu that has active children. Delete or disable children first.");

        // Soft delete using IsActive
        menu.IsActive = false;
        menu.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task<List<MenuResponseDto>> GetFullTreeAsync()
    {
        // Admin sees ALL menus (active and inactive) - SuperAdmin behavior
        var allMenus = await _context.SidebarMenus
            .OrderBy(m => m.OrderNo)
            .ToListAsync();

        return BuildTree(allMenus, null);
    }

    public async Task<List<MenuResponseDto>> GetUserTreeAsync(int userId, List<int> roleIds)
    {
        // Get menus accessible via role assignments
        var roleMenuIds = await _context.MenuRoles
            .Where(mr => roleIds.Contains(mr.RoleId))
            .Select(mr => mr.MenuId)
            .ToListAsync();

        // Get menus directly assigned to user
        var userMenuIds = await _context.MenuUsers
            .Where(mu => mu.UserId == userId)
            .Select(mu => mu.MenuId)
            .ToListAsync();

        var accessibleIds = roleMenuIds.Union(userMenuIds).ToHashSet();

        // Only active menus
        var allActiveMenus = await _context.SidebarMenus
            .Where(m => m.IsActive)
            .OrderBy(m => m.OrderNo)
            .ToListAsync();

        // Include parent menus of accessible items for proper tree rendering
        var filteredMenus = FilterAccessibleMenus(allActiveMenus, accessibleIds);

        return BuildTree(filteredMenus, null);
    }

    public async Task AssignRoleAsync(int menuId, int roleId)
    {
        var exists = await _context.MenuRoles.AnyAsync(mr => mr.MenuId == menuId && mr.RoleId == roleId);
        if (!exists)
        {
            _context.MenuRoles.Add(new MenuRole { MenuId = menuId, RoleId = roleId });
            await _context.SaveChangesAsync();
        }
    }

    public async Task AssignUserAsync(int menuId, int userId)
    {
        var exists = await _context.MenuUsers.AnyAsync(mu => mu.MenuId == menuId && mu.UserId == userId);
        if (!exists)
        {
            _context.MenuUsers.Add(new MenuUser { MenuId = menuId, UserId = userId });
            await _context.SaveChangesAsync();
        }
    }

    // Recursive tree builder
    private List<MenuResponseDto> BuildTree(List<SidebarMenu> menus, int? parentId)
    {
        return menus
            .Where(m => m.ParentId == parentId)
            .OrderBy(m => m.OrderNo)
            .Select(m => MapToDto(m, BuildTree(menus, m.Id)))
            .ToList();
    }

    // Filter accessible menus including their ancestors
    private List<SidebarMenu> FilterAccessibleMenus(List<SidebarMenu> allMenus, HashSet<int> accessibleIds)
    {
        var result = new HashSet<int>(accessibleIds);

        // Walk up to include parent menus
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (var menu in allMenus.Where(m => result.Contains(m.Id) && m.ParentId.HasValue))
            {
                if (result.Add(menu.ParentId!.Value))
                    changed = true;
            }
        }

        return allMenus.Where(m => result.Contains(m.Id)).ToList();
    }

    private static MenuResponseDto MapToDto(SidebarMenu menu, List<MenuResponseDto> children) => new()
    {
        Id = menu.Id,
        ParentId = menu.ParentId,
        Label = menu.Label,
        Path = menu.Path,
        Icon = menu.Icon,
        OrderNo = menu.OrderNo,
        IsActive = menu.IsActive,
        CreatedAt = menu.CreatedAt,
        UpdatedAt = menu.UpdatedAt,
        Children = children
    };
}
