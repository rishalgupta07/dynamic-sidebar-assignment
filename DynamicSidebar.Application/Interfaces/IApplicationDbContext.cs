using DynamicSidebar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicSidebar.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<SidebarMenu> SidebarMenus { get; }
    DbSet<Role> Roles { get; }
    DbSet<User> Users { get; }
    DbSet<MenuRole> MenuRoles { get; }
    DbSet<MenuUser> MenuUsers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
