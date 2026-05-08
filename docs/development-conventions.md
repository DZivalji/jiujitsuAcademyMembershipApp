# development-conventions.md

## Purpose

Define the shared repository and delivery conventions for the Jiu Jitsu academy membership system.

These conventions are the baseline for Phase 2 implementation work.
They help keep frontend, backend, testing, and documentation work consistent as the codebase grows.

---

## Repository Structure

Use the following root responsibilities:

* `frontend/` for the Next.js application and frontend tests
* `backend/` for the ASP.NET Core API, domain logic, infrastructure, and backend tests
* `testing/` for cross-project testing guidance, shared fixtures/scripts if needed later, and manual QA artifacts
* `docs/` for planning, architecture, API, workflow, and setup documentation

Rules:

* do not place production backend code in `frontend/`
* do not place frontend UI code in `backend/`
* do not use `testing/` as a replacement for app-local automated test folders
* keep shared documentation in `docs/`, not scattered across folders without reason

---

## Branch Naming

Use short, focused branch names tied to one concern.

Recommended patterns:

* `feat/<scope>-<short-description>`
* `fix/<scope>-<short-description>`
* `docs/<scope>-<short-description>`
* `refactor/<scope>-<short-description>`
* `test/<scope>-<short-description>`

Examples:

* `feat/auth-backend-foundation`
* `feat/frontend-login-page`
* `fix/member-status-validation`
* `docs/phase-2-plan`

Rules:

* use lowercase
* use hyphens, not spaces
* keep one branch focused on one deliverable
* avoid mixing docs, refactor, and feature work unless they are tightly coupled

---

## Commit Message Convention

Use small, clear commit messages aligned with project guidance.

Recommended format:

* `feat: add backend auth scaffolding`
* `fix: prevent invalid membership pause range`
* `docs: add development conventions`
* `test: add auth integration coverage`
* `refactor: simplify member status mapping`

Rules:

* start with a conventional type
* describe the outcome, not the process
* keep unrelated changes out of the same commit

---

## Environment File And Config Convention

Configuration must be environment-based and secrets must never be committed.

### Frontend

Expected files:

* `frontend/.env.example` committed with placeholder values
* `frontend/.env.local` for local development overrides
* `frontend/.env.test` only when test-specific frontend config is needed

Rules:

* only `NEXT_PUBLIC_` variables may be exposed to client code
* frontend secrets must not be stored in browser-accessible variables

### Backend

Preferred configuration sources:

* `backend/appsettings.json` for safe defaults
* `backend/appsettings.Development.json` for non-secret local development overrides when needed
* environment variables or secret manager for secrets
* `backend/.env.example` only if a dotenv-style workflow is later introduced

Rules:

* do not commit real secrets
* prefer platform-native ASP.NET Core configuration for backend services
* document every required environment variable in setup docs

### Shared Rules

* commit examples, never real secret values
* use clear variable names
* remove obsolete variables when setup changes

---

## Docker Workflow Convention

Use Docker Compose as the standard container-based local stack.

Current expected root file:

* `docker-compose.yml`

Current expected service roles:

* `database` for PostgreSQL
* `backend` for the ASP.NET Core API
* `frontend` for the Next.js app

Rules:

* keep browser-facing ports stable unless the project docs are updated too
* keep the frontend configured against the host-accessible backend URL for browser requests
* use container environment variables for non-secret local stack config
* keep database startup repeatable with health checks or equivalent dependency handling
* if backend startup depends on migrations, document whether they run automatically or manually
* update `README.md` and relevant setup docs whenever the Compose workflow changes

---

## DTO Naming Convention

Backend API contracts must be explicit and predictable.

Recommended backend naming:

* request DTOs: `CreateMemberRequestDto`, `UpdateMembershipRequestDto`
* response DTOs: `MemberResponseDto`, `MembershipSummaryResponseDto`
* list/query DTOs: `MemberListQueryDto`, `PagedResponseDto<T>`

Rules:

* never expose EF entities directly from controllers
* DTO names should describe the API use case
* do not use generic names like `DataDto` or `BaseDto` without strong reason
* place DTOs inside their feature folder when practical, such as `Application/Members/DTOs/`

Frontend naming guidance:

* mirror backend contract names where useful
* use clear UI-specific names for view models, such as `MemberTableRow` or `DashboardSummaryCard`
* keep form schema names aligned with the user action, such as `loginFormSchema`

---

## Route Folder Convention

### Frontend Routes

Use Next.js App Router structure under `frontend/src/app/`.

Primary route areas:

* `login/`
* `admin/`
* `check-in/`

Recommended admin feature grouping:

* `admin/members/`
* `admin/memberships/`
* `admin/sessions/`
* `admin/dashboard/`
* `admin/reports/`

Rules:

* use lowercase route folder names
* use kebab-case only when a route needs multiple words
* keep route files thin and move reusable logic out of route entries

### Backend Routes

Use REST endpoints under `/api`.

Examples:

* `/api/auth`
* `/api/members`
* `/api/memberships`
* `/api/sessions`
* `/api/attendance`

Rules:

* use plural resource names where practical
* keep endpoint naming consistent with `docs/api-spec.md`
* do not create ad hoc route patterns that bypass the API conventions
* add explicit versioning later only when the project has a real versioning need

---

## Backend Folder Convention

Backend code should be organized by layer first and by feature second where useful.

### Application

Prefer feature-first folders such as:

* `Application/Members/`
* `Application/Memberships/`
* `Application/Attendance/`
* `Application/Sessions/`
* `Application/Dashboard/`
* `Application/Common/`

Avoid growing broad technical buckets like top-level `Services/`, `DTOs/`, and `Validators/` when the code clearly belongs to one feature area.

### Domain

Use:

* `Domain/Entities/`
* `Domain/Enums/`
* `Domain/Exceptions/`
* `Domain/ValueObjects/`
* `Domain/Common/`

`Domain/Common/` is the place for shared kernel concepts if the project grows enough to need them.

### Infrastructure

Use:

* `Infrastructure/Persistence/`
* `Infrastructure/Repositories/`
* `Infrastructure/Identity/`
* `Infrastructure/Services/`
* `Infrastructure/Configurations/`

Put `AppDbContext`, EF configurations, and migrations under `Infrastructure/Persistence/`.

---

## Test Project And Folder Convention

Automated tests should stay close to the app they validate.

### Backend

Recommended structure:

* `backend/tests/UnitTests/`
* `backend/tests/IntegrationTests/`

Recommended naming:

* `Backend.UnitTests`
* `Backend.IntegrationTests`

### Frontend

Recommended structure:

* `frontend/src/tests/components/`
* `frontend/src/tests/e2e/`
* `frontend/src/tests/fixtures/`
* `frontend/src/tests/utils/`

### Root Testing Folder

Use `testing/` for:

* cross-project testing guidance
* shared test planning artifacts
* manual QA notes or release checklists
* future shared scripts only if they are truly cross-project

Do not use `testing/` as the main home for backend unit tests or frontend component tests.

---

## Documentation Convention

Use `docs/` for project-level documentation.

Rules:

* update docs when setup, architecture, API contracts, or workflows change
* prefer one clear source of truth per topic
* avoid duplicating the same rule across many files unless the duplication is intentional and maintained

---

## Definition Of Done For Step 1

Step 1 is complete when:

* the repository has a clear top-level `README.md`
* ignore rules cover common Node, .NET, env, and test artifacts
* a shared formatting baseline exists
* repo and delivery conventions are documented
* future Phase 2 work can start without guessing folder, branch, route, DTO, or test naming patterns
