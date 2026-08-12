using DynamicSidebar.Application.DTOs;
using DynamicSidebar.Application.Interfaces;
using DynamicSidebar.Application.Services;
using DynamicSidebar.Application.Validators;
using DynamicSidebar.Infrastructure.Data;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────
// Infrastructure — DbContext (PostgreSQL)
// ──────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register IApplicationDbContext → ApplicationDbContext
builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());

// ──────────────────────────────────────────────
// Application — BLL Services
// ──────────────────────────────────────────────
builder.Services.AddScoped<ISidebarMenuService, SidebarMenuService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ──────────────────────────────────────────────
// FluentValidation
// ──────────────────────────────────────────────
builder.Services.AddValidatorsFromAssemblyContaining<CreateMenuDtoValidator>();

// ──────────────────────────────────────────────
// OpenAPI / Swagger
// ──────────────────────────────────────────────
builder.Services.AddOpenApi();

// ──────────────────────────────────────────────
// JWT Authentication
// ──────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_key_for_dynamic_sidebar_app_12345";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin", "SuperAdmin"));
    options.AddPolicy("SuperAdminOnly", policy => policy.RequireRole("SuperAdmin"));
});

// ──────────────────────────────────────────────
// CORS
// ──────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ──────────────────────────────────────────────
// Auto-migrate on startup
// ──────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();
    try
    {
        db.Database.Migrate();
        logger.LogInformation("Database migration applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while applying database migrations.");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
// Note: UseHttpsRedirection removed — causes CORS preflight failures in dev (HTTP → HTTPS redirect strips CORS headers)


// ══════════════════════════════════════════════
// AUTH ENDPOINTS
// ══════════════════════════════════════════════

var auth = app.MapGroup("/api/auth");

// POST /api/auth/login
auth.MapPost("/login", async (LoginDto dto, IValidator<LoginDto> validator, IAuthService authService) =>
{
    var validation = await validator.ValidateAsync(dto);
    if (!validation.IsValid) return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

    var result = await authService.LoginAsync(dto);
    if (result == null) return Results.Unauthorized();
    return Results.Ok(result);
});

// POST /api/auth/register
auth.MapPost("/register", async (RegisterDto dto, IValidator<RegisterDto> validator, IAuthService authService) =>
{
    var validation = await validator.ValidateAsync(dto);
    if (!validation.IsValid) return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

    try
    {
        var result = await authService.RegisterAsync(dto);
        return Results.Ok(result);
    }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

// GET /api/auth/roles
auth.MapGet("/roles", async (IAuthService authService) =>
{
    var roles = await authService.GetRolesAsync();
    return Results.Ok(roles);
});

// GET /api/auth/users
auth.MapGet("/users", async (IAuthService authService) =>
{
    var users = await authService.GetUsersAsync();
    return Results.Ok(users);
}).RequireAuthorization("AdminOnly");

// ══════════════════════════════════════════════
// SIDEBAR ENDPOINTS  (Admin protected)
// ══════════════════════════════════════════════

var api = app.MapGroup("/api/sidebar").RequireAuthorization("AdminOnly");

// POST /api/sidebar
api.MapPost("/", async (CreateMenuDto dto, IValidator<CreateMenuDto> validator, ISidebarMenuService service) =>
{
    var validation = await validator.ValidateAsync(dto);
    if (!validation.IsValid) return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

    try
    {
        var result = await service.CreateMenuAsync(dto);
        return Results.Created($"/api/sidebar/{result.Id}", result);
    }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

// PUT /api/sidebar/{id}
api.MapPut("/{id:int}", async (int id, UpdateMenuDto dto, IValidator<UpdateMenuDto> validator, ISidebarMenuService service) =>
{
    var validation = await validator.ValidateAsync(dto);
    if (!validation.IsValid) return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

    try
    {
        var result = await service.UpdateMenuAsync(id, dto);
        return Results.Ok(result);
    }
    catch (KeyNotFoundException ex) { return Results.NotFound(new { message = ex.Message }); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

// DELETE /api/sidebar/{id}
api.MapDelete("/{id:int}", async (int id, ISidebarMenuService service) =>
{
    try
    {
        await service.DeleteMenuAsync(id);
        return Results.NoContent();
    }
    catch (KeyNotFoundException ex) { return Results.NotFound(new { message = ex.Message }); }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

// GET /api/sidebar/tree  (All menus — for Admin/SuperAdmin)
api.MapGet("/tree", async (ISidebarMenuService service) =>
{
    var tree = await service.GetFullTreeAsync();
    return Results.Ok(tree);
});

// POST /api/sidebar/assign-role
api.MapPost("/assign-role", async (AssignRoleDto req, ISidebarMenuService service) =>
{
    try
    {
        await service.AssignRoleAsync(req.MenuId, req.RoleId);
        return Results.Ok(new { message = "Role assigned successfully." });
    }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

// POST /api/sidebar/assign-user
api.MapPost("/assign-user", async (AssignUserDto req, ISidebarMenuService service) =>
{
    try
    {
        await service.AssignUserAsync(req.MenuId, req.UserId);
        return Results.Ok(new { message = "User assigned successfully." });
    }
    catch (Exception ex) { return Results.BadRequest(new { message = ex.Message }); }
});

// GET /api/sidebar/user  (Current logged-in user's sidebar)
app.MapGet("/api/sidebar/user", async (ClaimsPrincipal user, ISidebarMenuService service) =>
{
    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var role = user.FindFirst(ClaimTypes.Role)?.Value ?? "User";

    if (!int.TryParse(userIdClaim, out int userId))
        return Results.Unauthorized();

    // Map role name to role IDs (simplified — in real app use DB lookup)
    var roleIds = role switch
    {
        "SuperAdmin" => new List<int> { 1, 2, 3 },
        "Admin" => new List<int> { 2, 3 },
        _ => new List<int> { 3 }
    };

    var tree = await service.GetUserTreeAsync(userId, roleIds);
    return Results.Ok(tree);
}).RequireAuthorization();

app.Run();
