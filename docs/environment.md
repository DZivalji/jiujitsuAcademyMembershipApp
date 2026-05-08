# environment.md

## Purpose

Document the environment variables and runtime configuration currently used by the Phase 2 foundation.

This file is the setup reference for local direct-run workflows, Docker Compose, CI, and Playwright smoke testing.

---

## Frontend Variables

### Required

* `NEXT_PUBLIC_API_BASE_URL`
  * Purpose: browser-visible base URL for API requests
  * Local direct-run default: `http://localhost:5044/api`
  * Docker Compose value: `http://localhost:5044/api`

### Optional Playwright Variables

* `PLAYWRIGHT_BASE_URL`
  * Overrides the frontend URL used by Playwright
  * Default: `http://localhost:3000`
* `PLAYWRIGHT_API_BASE_URL`
  * Overrides the backend API URL used by Playwright web-server startup
  * Default: `http://localhost:5044/api`
* `PLAYWRIGHT_SKIP_WEBSERVER`
  * When set to `1`, Playwright reuses already-running frontend and backend services instead of starting them
* `PLAYWRIGHT_SKIP_PREREQ_CHECK`
  * When set to `1`, skips the local PostgreSQL prereq check before `npm run test:e2e`
* `PLAYWRIGHT_DB_HOST`
  * Overrides the PostgreSQL host checked by the Playwright prereq script
  * Default: `127.0.0.1`
* `PLAYWRIGHT_DB_PORT`
  * Overrides the PostgreSQL port checked by the Playwright prereq script
  * Default: `5432`
* `E2E_ADMIN_EMAIL`
  * Optional override for the seeded admin email used by Playwright auth smoke tests
  * Default: `admin@example.com`
* `E2E_ADMIN_PASSWORD`
  * Optional override for the seeded admin password used by Playwright auth smoke tests
  * Default: `Secret123!`

---

## Backend Variables

ASP.NET Core reads these from configuration sections in `appsettings.json`, `appsettings.Development.json`, or environment variables using `__` separators.

### App

* `App__Name`
  * Current development value: `Jiu Jitsu Academy Membership API`
* `App__AcademyTimeZone`
  * Current development value: `UTC`
  * Note: this should be replaced with the real academy timezone before production use

### Database

* `Database__ConnectionString`
  * Local development default from `appsettings.Development.json`:
    `Host=localhost;Port=5432;Database=jiujitsu_academy;Username=postgres;Password=postgres`
  * Docker Compose value:
    `Host=database;Port=5432;Database=jiujitsu_academy;Username=postgres;Password=postgres`

### JWT

* `Jwt__Issuer`
  * Current development value: `JiuJitsuAcademyMembershipApp`
* `Jwt__Audience`
  * Current development value: `JiuJitsuAcademyMembershipApp`
* `Jwt__SigningKey`
  * Current development-only value: `development-only-signing-key-replace-before-production`
* `Jwt__AccessTokenLifetimeMinutes`
  * Current value: `15`
* `Jwt__RefreshTokenLifetimeDays`
  * Current value: `7`

### CORS

* `Cors__AllowedOrigins__0`
  * Current development value: `http://localhost:3000`
  * Add more indexed values if more origins are needed later

### Development Admin Bootstrap

* `DevelopmentAdmin__AutoSeed`
  * Current development value: `true`
* `DevelopmentAdmin__Email`
  * Current development value: `admin@example.com`
* `DevelopmentAdmin__Password`
  * Current development value: `Secret123!`
* `DevelopmentAdmin__FullName`
  * Current development value: `Admin User`

Development admin bootstrapping exists only to unblock local development and auth smoke testing.
It is not a production account provisioning strategy.

---

## Local Run Commands

### Direct Run

Backend:

```powershell
dotnet run --project backend\src\Api\JiuJitsuAcademyMembershipApp.Api.csproj
```

Frontend:

```powershell
& 'D:\programi\npm.cmd' run dev --prefix frontend
```

### Database Bootstrap

Start PostgreSQL:

```powershell
.\backend\scripts\start-postgres.ps1
```

Stop PostgreSQL:

```powershell
.\backend\scripts\stop-postgres.ps1
```

Apply EF Core migrations:

```powershell
dotnet tool restore --tool-manifest backend\.config\dotnet-tools.json
dotnet tool run dotnet-ef database update --project backend\src\Infrastructure\JiuJitsuAcademyMembershipApp.Infrastructure.csproj --startup-project backend\src\Api\JiuJitsuAcademyMembershipApp.Api.csproj
```

### Docker Compose

```powershell
docker compose up --build
```

Stop:

```powershell
docker compose down
```

---

## Current Configuration Notes

* `frontend/.env.example` currently contains only `NEXT_PUBLIC_API_BASE_URL`
* backend development defaults live in `backend/src/Api/appsettings.Development.json`
* CI provisions PostgreSQL and applies backend migrations before Playwright auth smoke tests
* the current local/dev JWT signing key is intentionally non-production and must be replaced in secure deployment configuration
