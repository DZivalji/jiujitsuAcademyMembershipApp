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
* Phase 2 technical foundation is in place
* backend auth, starter schema, migrations, and cross-cutting API patterns are implemented
* frontend auth flow, protected admin routing, and shared UI/API foundations are implemented
* Docker Compose, CI baseline, and Playwright auth smoke scaffolding are documented for ongoing delivery
* the repository is ready for Phase 3 member and membership feature work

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
* [Phase 3 Plan](docs/phase-3-plan.md)
* [MVP Scope](docs/mvp-scope.md)
* [Architecture](docs/architecture.md)
* [Business Rules](docs/business-rules.md)
* [API Spec](docs/api-spec.md)
* [Testing Strategy](docs/testing.md)
* [Development Conventions](docs/development-conventions.md)
* [Environment Reference](docs/environment.md)
* [Phase 3 Handoff](docs/phase-3-handoff.md)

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
Environment variables and runtime configuration are documented in [docs/environment.md](docs/environment.md).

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

## Docker Compose Local Stack

The repository now includes a Docker-based local development stack for:

* PostgreSQL
* ASP.NET Core backend
* Next.js frontend

Start everything together:

```powershell
docker compose up --build
```

Useful URLs with the Compose stack:

* `http://localhost:3000/login`
* `http://localhost:5044/api/health`

What the stack does:

* waits for PostgreSQL before booting the backend
* applies backend EF Core migrations automatically on backend startup
* auto-seeds the development admin account in the backend container
* starts the frontend in dev mode with the backend API exposed on `http://localhost:5044`

Stop the stack:

```powershell
docker compose down
```

Stop the stack and remove the PostgreSQL volume:

```powershell
docker compose down --volumes
```

Common Docker notes:

* Docker Desktop must be running before `docker compose up`
* the frontend container runs `npm ci` on startup to keep container dependencies aligned with `package-lock.json`
* source code is bind-mounted into the frontend and backend containers for local iteration
* the PostgreSQL port remains exposed on `localhost:5432`, so existing backend scripts and Playwright prereq checks still work

## CI Baseline

GitHub Actions now includes two baseline workflows:

* `Backend CI` for backend restore, build, unit tests, and integration tests
* `Frontend CI` for frontend install, lint, typecheck, unit tests, production build, and Playwright auth smoke coverage

Frontend CI also provisions PostgreSQL, applies backend migrations, and then runs the Playwright smoke suite against the real frontend and backend startup flow.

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

## Local Auth Testing

To test the admin login flow in the browser, run both apps together:

```powershell
dotnet run --project backend\src\Api\JiuJitsuAcademyMembershipApp.Api.csproj
& 'D:\programi\npm.cmd' run dev --prefix frontend
```

Then open:

* `http://localhost:3000/login`

Development auth convenience behavior:

* backend development CORS allows `http://localhost:3000`
* backend development startup auto-seeds a local admin when missing

Default local admin credentials:

* email: `admin@example.com`
* password: `Secret123!`

## Local E2E Smoke Testing

Playwright auth smoke coverage now lives under `frontend/src/tests/e2e`.

Recommended local flow:

```powershell
.\backend\scripts\start-postgres.ps1
dotnet tool restore --tool-manifest backend\.config\dotnet-tools.json
dotnet tool run dotnet-ef database update --project backend\src\Infrastructure\JiuJitsuAcademyMembershipApp.Infrastructure.csproj --startup-project backend\src\Api\JiuJitsuAcademyMembershipApp.Api.csproj
& 'D:\programi\npm.cmd' run test:e2e --prefix frontend
```

Notes:

* the Playwright config starts the backend API and frontend app automatically unless `PLAYWRIGHT_SKIP_WEBSERVER=1`
* the E2E prereq check expects PostgreSQL on `localhost:5432` unless `PLAYWRIGHT_DB_HOST` or `PLAYWRIGHT_DB_PORT` are overridden
* local smoke tests assume the development auto-seeded admin account unless `E2E_ADMIN_EMAIL` and `E2E_ADMIN_PASSWORD` are overridden
