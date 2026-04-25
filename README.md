# Jiu Jitsu Academy Membership App

Membership management system for a Jiu Jitsu academy.

The product is planned to support:

* admin member management
* membership tracking
* PIN-based training check-in
* attendance tracking
* admin dashboard and reporting

Current repository status:

* Phase 1 planning documents are in place
* Phase 2 foundation work is in progress
* backend foundation, database setup, and backend cross-cutting setup are in place
* frontend Next.js foundation and route structure are now scaffolded for admin and check-in flows

---

## Repository Structure

```txt
/
  backend/
  frontend/
  testing/
  docs/
  README.md
  .gitignore
  .editorconfig
  agents.md
```

Folder responsibilities:

* `backend/` contains the ASP.NET Core API, domain, infrastructure, and backend tests
* `frontend/` contains the Next.js application, UI code, and frontend tests
* `testing/` contains cross-project testing guidance and any future shared test assets
* `docs/` contains planning, architecture, API, business-rule, and delivery documentation

---

## Key Documents

* [Project Plan](docs/plan.md)
* [Phase 2 Plan](docs/phase-2-plan.md)
* [MVP Scope](docs/mvp-scope.md)
* [Architecture](docs/architecture.md)
* [Business Rules](docs/business-rules.md)
* [API Spec](docs/api-spec.md)
* [Testing Strategy](docs/testing.md)
* [Development Conventions](docs/development-conventions.md)

---

## Delivery Phases

* Phase 1: planning and foundation definition
* Phase 2: project setup and technical foundation
* Phase 3: members and memberships core
* Phase 4: sessions and PIN check-in
* Phase 5: dashboard and reporting
* Phase 6: quality hardening and release readiness

---

## Development Notes

Implementation conventions are documented in [docs/development-conventions.md](docs/development-conventions.md).

Current frontend start command:

```powershell
& 'D:\programi\npm.cmd' run dev --prefix frontend
```

Useful local frontend URL:

* `http://localhost:3000/login`

Frontend environment example:

* `frontend/.env.example`

Current backend start command:

```powershell
dotnet run --project backend\src\Api\JiuJitsuAcademyMembershipApp.Api.csproj
```

Useful local backend URLs:

* `http://localhost:5044/`
* `http://localhost:5044/api/health`
* `https://localhost:7133/api/health`

The root URL redirects to the health endpoint in the current scaffold so local startup gives immediate feedback that the API is running.

## Local PostgreSQL For Backend

Recommended local database path:

* use Docker PostgreSQL instead of installing PostgreSQL directly on the machine

Start the local PostgreSQL container:

```powershell
.\backend\scripts\start-postgres.ps1
```

Stop the local PostgreSQL container:

```powershell
.\backend\scripts\stop-postgres.ps1
```

Default local database settings in development:

* host: `localhost`
* port: `5432`
* database: `jiujitsu_academy`
* username: `postgres`
* password: `postgres`

Run backend migrations after the container is up:

```powershell
dotnet tool restore --tool-manifest backend\.config\dotnet-tools.json
dotnet tool run dotnet-ef database update --project backend\src\Infrastructure\JiuJitsuAcademyMembershipApp.Infrastructure.csproj --startup-project backend\src\Api\JiuJitsuAcademyMembershipApp.Api.csproj
```
