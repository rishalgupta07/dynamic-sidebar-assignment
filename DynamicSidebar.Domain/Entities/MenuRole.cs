namespace DynamicSidebar.Domain.Entities;

public class MenuRole
{
    public int MenuId { get; set; }
    public SidebarMenu Menu { get; set; } = null!;
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
