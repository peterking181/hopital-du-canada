# HOPITAL DU CANADA — Claude Code Instructions

## Project Overview

ASP.NET Core 10 MVC monolith. Hospital management system with patients, admissions, consultations, doctors, nurse/admin staff, beds, and leave management. Cookie-based auth with three roles: Admin, Doctor, Nurse.

**Working directory:** `C:\Users\admin\OneDrive\Bureau\C#\HospitalNLH`

## How to Run

```powershell
cd HospitalNLH
dotnet run
# → http://localhost:5257
# Default login: admin / Admin@123
```

Kill a stale process before running if you get a file-lock build error:
```powershell
Stop-Process -Name HospitalNLH -Force
```

## Tech Stack

- ASP.NET Core 10 MVC + Razor Views
- EF Core 9 (SQLite locally, PostgreSQL on Railway via `DATABASE_URL`)
- Cookie auth + BCrypt (BCrypt.Net-Next)
- Bootstrap 5.3 + Font Awesome 6.5

## Architecture

**N-tier MVC — no services layer.** Controllers query `HospitalDbContext` directly.

```
Controllers/ → HospitalDbContext (EF Core) → SQLite/PostgreSQL
             ↓
Views/ (Razor) ← ViewModels/ (Dashboard, Staff, Login)
```

Key files:
- `Program.cs` — bootstraps PORT binding, DB selection (SQLite vs Postgres), EnsureCreated
- `Data/HospitalDbContext.cs` — all entity config + HasData() seeding
- `Views/Shared/_Layout.cshtml` — master layout: sidebar (role-aware), topbar with back/forward nav and "PROJECT C#" branding

## Database Schema (Key Relationships)

```
AppUser  ──FK──►  Doctor  ──► Admissions, Consultations, Leaves
Patient  ──────►  Admissions, Consultations
Patient  ──FK──►  Insurance
Bed      ──FK──►  Department, BedType
Admission ──FK──► Patient, Doctor, Bed
```

Seed data (from `HasData`): 4 BedTypes, 6 Departments, 5 Insurance providers, 1 Admin user.

## Roles & Access

| Role | Key permissions |
|---|---|
| `Admin` | Everything: staff mgmt, doctors, departments, beds, insurance, approve leaves |
| `Doctor` | Add/edit patients, create admissions & consultations, own leaves |
| `Nurse` | View patients, create/edit admissions, view consultations, own leaves |

**Login gate:** `AuthController.Login` rejects any role other than Admin, Doctor, Nurse.

## Patterns & Conventions

- **Controller auth:** `[Authorize]` on class, specific roles on individual actions
- **Role strings:** always the exact strings `"Admin"`, `"Doctor"`, `"Nurse"` — never enums
- **Password hashing:** `BCrypt.Net.BCrypt.HashPassword()` / `Verify()`
- **Bed creation:** beds are created ONLY during admission (no standalone Create in BedsController)
- **ViewBag for dropdowns:** SelectList populated in private `PopulateLists()` helper in each controller
- **TempData alerts:** `TempData["Success"]` and `TempData["Error"]` displayed by layout

## Deployment (Railway)

See `README.md` for full guide. Short version:
1. Add PostgreSQL plugin → `DATABASE_URL` is auto-set
2. Add `ASPNETCORE_ENVIRONMENT=Production`
3. Railway detects `Dockerfile` and builds automatically
4. Health check: `GET /health`

## Common Tasks

**Add a new controller/resource:**
1. Create model in `Models/`
2. Add DbSet in `HospitalDbContext`
3. Create controller in `Controllers/`
4. Create views in `Views/ControllerName/`
5. Add sidebar link in `Views/Shared/_Layout.cshtml`

**Change role permissions on an action:**
```csharp
[Authorize(Roles = "Admin,Doctor")]  // comma-separated, no spaces around commas
```

**Add a new staff member programmatically:**
Use `Staff/Create` UI — or seed in `HospitalDbContext.SeedData()` using `AppUser` with `BCrypt.Net.BCrypt.HashPassword(password)`.
