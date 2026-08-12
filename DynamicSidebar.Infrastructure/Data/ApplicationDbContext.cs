using DynamicSidebar.Application.Interfaces;
using DynamicSidebar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicSidebar.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<SidebarMenu> SidebarMenus => Set<SidebarMenu>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<MenuRole> MenuRoles => Set<MenuRole>();
    public DbSet<MenuUser> MenuUsers => Set<MenuUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // SidebarMenu self-referencing
        modelBuilder.Entity<SidebarMenu>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Label).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Path).HasMaxLength(200);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.HasOne(e => e.Parent)
                  .WithMany(e => e.Children)
                  .HasForeignKey(e => e.ParentId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Role
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
        });

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasOne(e => e.Role)
                  .WithMany(e => e.Users)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // MenuRole - composite PK (Many-to-Many)
        modelBuilder.Entity<MenuRole>(entity =>
        {
            entity.HasKey(e => new { e.MenuId, e.RoleId });
            entity.HasOne(e => e.Menu)
                  .WithMany(e => e.MenuRoles)
                  .HasForeignKey(e => e.MenuId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Role)
                  .WithMany(e => e.MenuRoles)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // MenuUser - composite PK (Many-to-Many)
        modelBuilder.Entity<MenuUser>(entity =>
        {
            entity.HasKey(e => new { e.MenuId, e.UserId });
            entity.HasOne(e => e.Menu)
                  .WithMany(e => e.MenuUsers)
                  .HasForeignKey(e => e.MenuId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User)
                  .WithMany(e => e.MenuUsers)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "SuperAdmin" },
            new Role { Id = 2, Name = "Admin" },
            new Role { Id = 3, Name = "User" }
        );

        // Seed SuperAdmin user (password: Admin@123)
        // SHA256 of "Admin@123"
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "superadmin",
                PasswordHash = "6G94qKPK8LYNjnTllCqm2G3BUM08AzOK7yW30tfjrMc=",
                RoleId = 1
            },
            new User
            {
                Id = 2,
                Username = "admin",
                PasswordHash = "r7JYQ+L6xhGm/iIEJuUwXk8xRi4PIiILHdCnLd9Yxak=",
                RoleId = 2
            }
        );
    }
}
