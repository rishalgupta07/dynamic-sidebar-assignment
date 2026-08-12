namespace DynamicSidebar.Application.DTOs;

public class CreateMenuDto
{
    public string Label { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int? ParentId { get; set; }
    public int OrderNo { get; set; }
}

public class UpdateMenuDto
{
    public string Label { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int? ParentId { get; set; }
    public int OrderNo { get; set; }
    public bool IsActive { get; set; }
}

public class MenuResponseDto
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int OrderNo { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<MenuResponseDto> Children { get; set; } = new();
}

public class AssignRoleDto
{
    public int MenuId { get; set; }
    public int RoleId { get; set; }
}

public class AssignUserDto
{
    public int MenuId { get; set; }
    public int UserId { get; set; }
}
