# Dynamic Sidebar Management System

A full-stack dynamic sidebar management module built with:
- **Backend**: .NET 10 Minimal API, N-Layer Architecture, EF Core 9, PostgreSQL, JWT Auth, FluentValidation
- **Frontend**: Next.js 15, React, TypeScript, Tailwind CSS, Axios, React Hook Form

---

## Architecture

```
DynamicSidebarApp/
├── DynamicSidebar.Domain/          # Entities, Enums (no dependencies)
├── DynamicSidebar.Application/     # DTOs, Interfaces, Services, Validators (BLL)
├── DynamicSidebar.Infrastructure/  # DbContext, Migrations (DAL)
├── DynamicSidebar.Shared/          # ApiResponse wrappers
├── DynamicSidebar.Api/             # Minimal API endpoints (entry point)
└── frontend/                       # Next.js frontend
```

## Prerequisites

- .NET 10 SDK
- Node.js 18+
- PostgreSQL running locally

---

## Backend Setup

### 1. Configure Database
Update `DynamicSidebar.Api/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=DynamicSidebarDb;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "super_secret_key_for_dynamic_sidebar_app_12345_SECURE"
  }
}
```

### 2. Run the API
```bash
cd DynamicSidebarApp
dotnet run --project DynamicSidebar.Api
```
> Database migrations run **automatically** on startup. Seed data (roles + default users) is included.

### Default Users
| Username | Password | Role |
|---|---|---|
| `superadmin` | `Admin@123` | SuperAdmin |
| `admin` | `Admin@123` | Admin |

---

## Frontend Setup

```bash
cd frontend
npm install
npm run dev
```
Frontend runs at: **http://localhost:3000**

---

## API Endpoints

### Auth
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/login` | None | Login and get JWT |
| POST | `/api/auth/register` | None | Register new user |
| GET | `/api/auth/roles` | None | Get all roles |
| GET | `/api/auth/users` | Admin | Get all users |

### Sidebar
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/sidebar` | Admin | Create menu |
| PUT | `/api/sidebar/{id}` | Admin | Update menu |
| DELETE | `/api/sidebar/{id}` | Admin | Soft delete menu |
| GET | `/api/sidebar/tree` | Admin | Get full tree |
| POST | `/api/sidebar/assign-role` | Admin | Assign menu to role |
| POST | `/api/sidebar/assign-user` | Admin | Assign menu to user |
| GET | `/api/sidebar/user` | Any User | Get current user's sidebar |

---

## Frontend Pages

| Route | Description |
|---|---|
| `/login` | Login page |
| `/admin` | Sidebar management (Create/Edit/Delete) |
| `/admin/assign-role` | Assign menus to roles |
| `/admin/assign-user` | Assign menus directly to users |

---

## Business Rules Implemented

- ✅ Duplicate labels under same parent are rejected
- ✅ Child menu path is required (parent path is optional)
- ✅ Soft delete only (IsActive = false)
- ✅ Cannot delete a menu with active children
- ✅ Inactive menus not shown to regular users
- ✅ SuperAdmin sees all menus (active + inactive)
- ✅ Menus sorted by OrderNo always
- ✅ JWT-based authorization (Admin/SuperAdmin for management)
