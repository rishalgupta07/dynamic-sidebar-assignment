namespace DynamicSidebar.Domain.Entities;

public class MenuUser
{
    public int MenuId { get; set; }
    public SidebarMenu Menu { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
