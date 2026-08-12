namespace DynamicSidebar.Domain.Entities;

public class SidebarMenu
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int OrderNo { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public SidebarMenu? Parent { get; set; }
    public ICollection<SidebarMenu> Children { get; set; } = new List<SidebarMenu>();
    public ICollection<MenuRole> MenuRoles { get; set; } = new List<MenuRole>();
    public ICollection<MenuUser> MenuUsers { get; set; } = new List<MenuUser>();
}
