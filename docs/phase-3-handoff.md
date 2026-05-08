# phase-3-handoff.md

## Purpose

Provide the close-out summary for Phase 2 and the practical starting point for Phase 3 implementation work.

Phase 2 established the platform foundation.
Phase 3 begins the first real business feature slice: members and memberships.

---

## Phase 2 Outcome

The repository now has:

* runnable ASP.NET Core backend foundation
* runnable Next.js frontend foundation
* PostgreSQL schema baseline with starter domain entities
* admin authentication with login, refresh, logout, and `/api/auth/me`
* backend and frontend automated test baselines
* Playwright auth smoke scaffolding
* Docker Compose local development setup
* GitHub Actions CI baseline

---

## Verified Commands

The following commands were verified during the Phase 2 close-out work:

### Backend

* `dotnet build backend/JiuJitsuAcademyMembershipApp.Backend.sln --configuration Release`
* `dotnet test backend/tests/UnitTests/JiuJitsuAcademyMembershipApp.UnitTests.csproj --configuration Release --no-build`
* `dotnet test backend/tests/IntegrationTests/JiuJitsuAcademyMembershipApp.IntegrationTests.csproj --configuration Release --no-build`

### Frontend

* `npm run lint`
* `npm run typecheck`
* `npm run test`
* `npm run build`
* `npm run test:e2e -- --list`

Note:

* full local Playwright execution still depends on PostgreSQL being reachable on `localhost:5432`
* local Docker-based verification requires Docker Desktop to be running

---

## Intentionally Deferred To Phase 3

The following areas remain intentionally unfinished and should not be mistaken for missing foundation work:

* member CRUD endpoints and admin screens
* membership plan CRUD endpoints and screens
* member-to-membership assignment flows
* membership renewal, pause, resume, and cancellation workflows
* real dashboard data integration
* reports and CSV export implementation
* public PIN check-in business flow
* session management business flow
* member search/filter experience backed by real API data

Frontend-specific deferrals:

* standard shared server-state/query library adoption for data-driven admin screens
* broader Playwright coverage beyond auth smoke paths
* page-object or fixture architecture for E2E tests once the suite grows

Security and auth hardening deferrals:

* refresh token reuse detection with token-family revocation
* explicit CSRF hardening for cookie refresh requests through origin or referer validation
* auth and PIN endpoint rate limiting
* forgot-password and password reset flows
* MFA

---

## Known Follow-Ups

These are not blockers for Phase 3, but they should stay visible:

* Docker Compose syntax is validated, but a full live `docker compose up` verification was blocked on this machine when Docker Desktop was unavailable
* the local PostgreSQL helper scripts now fail fast when Docker is unavailable, but they still assume Docker Desktop is the local database runtime
* the current academy timezone is still `UTC` until the real academy timezone is confirmed
* the development admin auto-seed path is intentionally a local-development convenience only

---

## Recommended Phase 3 Start Sequence

1. Standardize the first backend feature slice under `Application/Members/` using the existing auth and validation patterns.
2. Implement member list and member create/update endpoints before deeper membership workflows.
3. Decide whether to introduce the shared frontend query/server-state library immediately before the first real member screens expand.
4. Build the admin member list screen with search, filter, loading, error, and empty states against the real API.
5. Add automated coverage for the first real member management flows before expanding into memberships.

Recommended first Phase 3 backend targets:

* `GET /api/members`
* `POST /api/members`
* `GET /api/members/{id}`
* `PUT /api/members/{id}`

Recommended first Phase 3 frontend targets:

* admin members index page bound to the real API
* member create form with shared validation and error handling
* member detail shell ready for membership history integration

---

## Working References

Use these as the primary references when starting Phase 3:

* `docs/api-spec.md`
* `docs/business-rules.md`
* `docs/architecture.md`
* `docs/testing.md`
* `docs/environment.md`
* `docs/phase-2-plan.md`

---

## Phase 3 Entry Check

Phase 3 can begin when a teammate can:

* clone the repository
* choose either direct-run or Docker setup
* start PostgreSQL, backend, and frontend successfully
* log in with the development admin account
* understand that the next feature slice is members first, then memberships
