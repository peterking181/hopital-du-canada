# HOPITAL DU CANADA — PROJECT C\#

A full-featured hospital management system built with **ASP.NET Core 10 MVC**, using SQLite locally and PostgreSQL in production (Railway).

---

## Features

| Module | Description |
|---|---|
| **Dashboard** | Live stats — patients, doctors, active admissions, consultations, bed occupancy, pending leaves |
| **Patients** | Register, search, edit, and manage patient records (Admin & Doctor only for create/edit) |
| **Admissions** | Admit patients with inline bed creation, assign doctors, schedule surgery, discharge |
| **Consultations** | Schedule and track doctor-patient consultations with status updates |
| **Doctors** | Full doctor profiles — admissions, consultations, leave history |
| **Staff Management** | Add/edit/remove nurses, admin users, and doctor accounts with password management |
| **Departments** | Manage hospital departments |
| **Beds** | View bed occupancy; beds are created during patient admissions |
| **Insurance** | Manage insurance providers linked to patients |
| **Leave Requests** | Doctors submit leave requests; admins approve/reject |

---

## Tech Stack

- **Framework:** ASP.NET Core 10 MVC
- **ORM:** Entity Framework Core 9
- **Database:** SQLite (local) / PostgreSQL (production via Railway)
- **Auth:** Cookie-based authentication with BCrypt password hashing
- **UI:** Bootstrap 5.3, Font Awesome 6.5, Orbitron (Google Fonts)

---

## Roles & Permissions

| Role | Login | Add Patient | Add Admission | Staff Mgmt | Admin Panel |
|---|---|---|---|---|---|
| **Admin** | ✅ | ✅ | ✅ | ✅ | ✅ |
| **Doctor** | ✅ | ✅ | ✅ | ❌ | ❌ |
| **Nurse** | ✅ | ❌ | ✅ | ❌ | ❌ |

---

## Local Development

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run

```bash
cd HospitalNLH
dotnet run
```

App starts at `http://localhost:5257` (or the port shown in the console).

### Default Admin Credentials

```
Username: admin
Password: Admin@123
```

> Change this immediately after first login in Staff Management.

---

## Deploy to Railway (Monolith)

### 1. Create a Railway project

Go to [railway.app](https://railway.app), create a new project, and connect your GitHub repo (or deploy from CLI).

### 2. Add a PostgreSQL database

Inside your Railway project → **New** → **Database** → **PostgreSQL**.  
Railway automatically sets the `DATABASE_URL` environment variable — the app picks it up with no extra config.

### 3. Set environment variables

In **Railway → Service → Variables**, add:

| Variable | Value |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |

> `PORT` and `DATABASE_URL` are set automatically by Railway.

### 4. Deploy

Railway detects the `Dockerfile` automatically and builds + deploys.  
Schema and seed data (including the admin user) are created on first boot via `EnsureCreated`.

### Health check

Railway monitors `GET /health` — returns `200 OK` with `{ "status": "healthy" }`.

---

## Project Structure

```
HospitalNLH/
├── Controllers/          # MVC controllers (one per resource)
├── Data/
│   └── HospitalDbContext.cs   # EF Core context + seed data
├── Models/               # Domain entities
├── ViewModels/           # Dashboard, Staff, Login view models
├── Views/                # Razor views (per controller)
│   ├── Shared/
│   │   └── _Layout.cshtml    # Master layout — sidebar, topbar, back/forward nav
│   └── Staff/            # Staff management views
├── wwwroot/              # Static assets (CSS, JS)
├── Dockerfile            # Multi-stage build for Railway
├── railway.json          # Railway deploy config
└── Program.cs            # App bootstrap — PORT, DB selection, middleware
```

---

## Environment Variables Reference

| Variable | Required in prod | Description |
|---|---|---|
| `DATABASE_URL` | ✅ | PostgreSQL URL (auto-set by Railway plugin) |
| `PORT` | ✅ | HTTP port (auto-set by Railway) |
| `ASPNETCORE_ENVIRONMENT` | Recommended | Set to `Production` |

---

## License

MIT
