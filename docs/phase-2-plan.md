# phase-2-plan.md

## Purpose

Define the step-by-step implementation plan for Phase 2 of the Jiu Jitsu academy membership system.

Phase 2 starts actual delivery work.
Its goal is to establish a reliable technical foundation so later feature phases can be built quickly, safely, and consistently.

This document expands the high-level Phase 2 note in `docs/plan.md`.

---

## Phase 2 Summary

Phase 2 focuses on project setup and technical foundation.

By the end of Phase 2, the team should have:

* runnable frontend and backend applications
* shared project conventions
* PostgreSQL connectivity and migration workflow
* Docker-based local development
* CI baseline
* authentication foundation for admin-only MVP access
* testing baseline for backend, frontend, and end-to-end flows

Phase 2 does not complete member management, memberships, sessions, check-in, dashboards, or reports.
It prepares the system so those features can be implemented cleanly in later phases.

---

## Phase 2 Objectives

* turn planning decisions into working project foundations
* reduce setup friction for development and onboarding
* establish security, validation, error handling, and testing patterns early
* create a stable base for Phase 3 through Phase 6 delivery
* prevent architecture drift between frontend, backend, and infrastructure

---

## Scope

### In Scope

* frontend project initialization
* backend project initialization
* database setup and initial schema baseline
* environment configuration strategy
* Docker and Docker Compose local setup
* CI workflow baseline
* admin authentication foundation
* shared API conventions and starter plumbing
* baseline logging, error handling, and validation setup
* baseline automated test setup
* developer onboarding documentation updates

### Out Of Scope

* full member CRUD implementation
* full membership management flows
* session management features
* PIN check-in business flow
* dashboard metrics implementation
* reporting and CSV export implementation
* advanced observability tooling
* production deployment automation
* post-MVP roles such as staff or member self-service

---

## Entry Criteria

Phase 2 should begin only after the Phase 1 planning documents are accepted as the working baseline:

* `docs/plan.md`
* `docs/mvp-scope.md`
* `docs/architecture.md`
* `docs/business-rules.md`
* `docs/api-spec.md`
* `docs/testing.md`

---

## Workstreams

Phase 2 should be executed through the following workstreams:

1. repository and developer workflow setup
2. backend foundation
3. frontend foundation
4. database and infrastructure foundation
5. authentication foundation
6. testing and CI baseline
7. documentation and handoff

---

## Step-By-Step Plan

## Step 1. Confirm repo structure and delivery conventions

Goal:
Make the repository predictable before adding feature code.

Tasks:

* confirm root structure for `frontend`, `backend`, `docs`, and `testing`
* add or refine root `README.md` with setup overview
* define naming conventions for branches, env files, DTOs, route folders, and test projects
* confirm `.gitignore` coverage for Node, .NET, env files, build output, and test artifacts
* add editor/tooling basics if missing, such as formatting or workspace config

Outputs:

* stable repository structure
* documented development conventions
* clean ignore rules

Dependencies:

* none

Acceptance criteria:

* a new developer can understand where code belongs
* local generated files and secrets are not accidentally committed

---

## Step 2. Initialize backend solution and project layout

Goal:
Create the ASP.NET Core foundation using the layered structure defined in planning docs.

Tasks:

* create backend solution and projects for API, Application, Domain, Infrastructure, and tests
* wire project references according to architecture rules
* add shared dependency injection entry points
* add starter folders for controllers, middleware, responses, errors, feature-first application modules, domain primitives, and persistence
* add baseline packages for EF Core, PostgreSQL, auth, validation, testing, and logging

Outputs:

* building backend solution
* clean layered project structure
* dependency registration skeleton
* feature-first application layout ready for later implementation

Dependencies:

* Step 1

Acceptance criteria:

* backend solution restores and builds
* project references follow documented dependency direction
* no business logic is placed in controllers or infrastructure setup

---

## Step 3. Initialize frontend app and folder structure

Goal:
Create the Next.js frontend foundation with the agreed structure and UX basics.

Tasks:

* initialize Next.js app with TypeScript and Tailwind CSS
* create base route structure for `login`, `admin`, and `check-in`
* create shared folders for `components`, `features`, `lib`, `hooks`, `styles`, `types`, and tests
* configure linting, formatting, path aliases, and environment variable usage
* establish base layout, theme tokens, and reusable UI primitives

Outputs:

* runnable frontend app
* agreed folder structure
* baseline layout and styling foundation

Dependencies:

* Step 1

Acceptance criteria:

* frontend app starts locally
* folder structure matches `frontend/agents.md`
* route and component organization is ready for later feature work

---

## Step 4. Setup database, EF Core, and migration workflow

Goal:
Prepare PostgreSQL connectivity and schema evolution before feature implementation.

Tasks:

* configure PostgreSQL connection handling with environment variables
* create initial `DbContext`
* add baseline entity configurations and migration setup
* establish migration naming and review conventions
* create initial database bootstrap process for local development
* document how to run migrations locally and in CI

Outputs:

* working PostgreSQL connection
* repeatable migration workflow
* initial schema baseline suitable for later feature phases

Dependencies:

* Step 2

Acceptance criteria:

* backend can connect to PostgreSQL locally
* first migration can be created and applied successfully
* migration process is documented and repeatable

---

## Step 5. Add backend cross-cutting foundations

Goal:
Establish the patterns every later endpoint will rely on.

Tasks:

* add centralized exception handling middleware
* implement standard API error response shape
* add request validation pipeline
* add structured logging baseline
* add health check endpoint
* add configuration binding for app settings, JWT settings, and database settings
* add UTC and timezone handling conventions in code where applicable

Outputs:

* consistent backend request pipeline
* standard error handling and logging
* configuration model ready for secure environment-based setup

Dependencies:

* Step 2
* Step 4

Acceptance criteria:

* validation failures return the agreed error shape
* unexpected exceptions are handled centrally
* sensitive values are not logged

---

## Step 6. Add frontend cross-cutting foundations

Goal:
Set up the shared frontend patterns before building business screens.

Tasks:

* add API client layer in `lib/api`
* add auth utility layer in `lib/auth`
* add shared form and validation setup using React Hook Form and Zod
* create baseline reusable components for layout, buttons, inputs, tables, dialogs, alerts, and empty states
* add loading, error, and not-found route handling patterns
* define how frontend maps backend error codes to user-facing messages
* keep frontend auth/session storage lightweight here and defer final secure session behavior to Step 7
* defer introducing a server-state/query library until the first authenticated or data-driven screens in Step 7 frontend scope or Phase 3

Outputs:

* frontend plumbing for API calls and auth state
* reusable UI primitives and patterns
* shared validation and error mapping approach
* a frontend structure that can accept a standardized query/state layer without screen-level rewrites

Dependencies:

* Step 3
* Step 5

Acceptance criteria:

* new screens can reuse shared API and form patterns
* loading and error handling patterns are established
* frontend does not scatter raw fetch logic across components

---

## Step 7. Implement admin authentication foundation

Goal:
Deliver the minimum auth plumbing required for protected MVP admin access.

Detailed breakdown:

* see `docs/phase-2-step-7-auth-plan.md`

Tasks:

* implement backend admin login endpoint
* implement password hashing and secure credential verification
* implement JWT access token issuing
* implement refresh token creation, rotation, storage, and revocation baseline
* add protected `/api/auth/me`, `/api/auth/refresh`, and `/api/auth/logout` flows
* add backend authorization policies for admin-only MVP access
* create frontend login page and auth session handling
* add protected admin route behavior in frontend
* replace any temporary frontend session approach with one aligned to the backend access-token and refresh-cookie model
* introduce the standard frontend server-state/query pattern here if authenticated screens or `/api/auth/me`-driven state require it; otherwise make it the first task in Phase 3 frontend work

Outputs:

* working admin authentication foundation
* protected backend and frontend admin entry points
* reusable auth plumbing for later feature phases
* frontend session handling aligned with the actual backend auth contract

Dependencies:

* Step 2
* Step 5
* Step 6

Acceptance criteria:

* admin can log in and reach protected routes
* unauthenticated access is blocked
* access and refresh token behavior follows `docs/api-spec.md`
* password hashes and tokens are handled securely

---

## Step 8. Add starter domain and schema baseline for future phases

Goal:
Create enough structure to unblock Phase 3 and Phase 4 without prematurely implementing full features.

Tasks:

* define starter entities for admin user/account, member, membership plan, membership, training session, and attendance
* add enum and status definitions aligned with `docs/business-rules.md`
* add database constraints and indexes that are already known
* avoid over-building services or endpoints that belong to later phases

Outputs:

* stable starter domain model
* schema baseline aligned with planned MVP resources

Dependencies:

* Step 4
* Step 5

Acceptance criteria:

* core entities exist with reasonable baseline fields
* schema supports later feature work without major redesign
* Phase 2 stays focused on foundation, not feature completion

---

## Step 9. Establish automated test foundations

Goal:
Make quality checks part of the platform before feature volume grows.

Tasks:

* configure backend unit test project
* configure backend integration test project and test database strategy
* configure frontend unit/component test setup
* configure Playwright baseline with at least smoke-level scaffolding
* add initial tests for auth and shared critical plumbing
* document test commands and expectations
* treat Step 9 as the formal frontend test baseline, but begin adding auth and critical screen coverage as soon as Step 7 introduces real interactive flows

Outputs:

* runnable test suites for backend and frontend foundations
* initial auth coverage
* baseline E2E scaffolding

Dependencies:

* Step 2
* Step 3
* Step 7

Acceptance criteria:

* test commands run locally
* auth foundation has automated coverage
* future feature work has an established testing home

---

## Step 10. Add Docker-based local development setup

Goal:
Make local setup repeatable across machines.

Tasks:

* create `docker-compose.yml` for frontend, backend, and database
* define container environment variables and ports
* support backend startup with database dependency
* support frontend startup against backend API
* document common Docker workflows and troubleshooting

Outputs:

* dockerized local development stack
* predictable startup flow for onboarding and testing

Dependencies:

* Step 2
* Step 3
* Step 4

Acceptance criteria:

* core services can start together locally
* local setup is documented for both Docker and direct-run workflows

---

## Step 11. Create CI baseline

Goal:
Prevent foundation regressions and make quality visible early.

Tasks:

* add GitHub Actions workflow for frontend checks
* add GitHub Actions workflow for backend checks
* include restore/install, lint, type check, build, and test steps
* include integration-test support if feasible in CI environment
* fail CI on broken foundation checks

Outputs:

* working CI baseline for frontend and backend
* early automated feedback for pull requests

Dependencies:

* Step 9
* Step 10 where useful for service setup

Acceptance criteria:

* CI runs the agreed minimum checks from `docs/testing.md`
* failures are visible before later feature phases expand

---

## Step 12. Finish documentation and Phase 3 handoff

Goal:
Close Phase 2 with clear guidance for the next implementation phase.

Tasks:

* update `README.md` with final Phase 2 setup steps
* update architecture or API docs only where actual implementation decisions refined them
* document environment variables and local run commands
* record known technical debt, shortcuts, and follow-up items
* confirm what is intentionally deferred to Phase 3

Outputs:

* accurate setup and onboarding docs
* clean handoff into member and membership implementation

Dependencies:

* all previous steps

Acceptance criteria:

* a teammate can clone the repo, start the stack, and understand next implementation targets
* deferred work is explicit instead of hidden

---

## Recommended Sequence By Track

### Backend

1. Step 2
2. Step 4
3. Step 5
4. Step 7 backend scope
5. Step 8
6. Step 9 backend scope

### Frontend

1. Step 3
2. Step 6
3. Step 7 frontend scope
4. Step 9 frontend scope

### DevOps / Shared

1. Step 1
2. Step 10
3. Step 11
4. Step 12

---

## Suggested Milestones

### Milestone A - Projects Running

Includes:

* Step 1
* Step 2
* Step 3

Result:

* frontend and backend boot successfully with agreed structure

### Milestone B - Core Platform Ready

Includes:

* Step 4
* Step 5
* Step 6

Result:

* database, request pipeline, API client, and shared patterns are established

### Milestone C - Auth Ready

Includes:

* Step 7
* Step 8

Result:

* admin auth works and starter domain model is ready for Phase 3

### Milestone D - Team Ready To Build Features

Includes:

* Step 9
* Step 10
* Step 11
* Step 12

Result:

* testing, Docker, CI, and docs support ongoing feature delivery

---

## Risks And Watchouts

* building too much feature logic during Phase 2 will slow progress and blur scope
* unclear environment setup can block the whole team early
* auth shortcuts taken now will create security debt later
* inconsistent DTOs or error shapes will cause frontend/backend contract drift
* poor migration discipline can create database churn before Phase 3 starts
* skipping test setup now will make later business-rule testing much harder

---

## Open Questions

At the current planning level, no new Phase 2-specific blocking questions are required.

Implementation-time choices that may still need explicit confirmation:

* exact .NET version
* exact Next.js version
* package manager choice for frontend
* test database approach in CI
* whether Phase 2 should seed a default admin account locally
* whether the frontend query/state layer is finalized in Step 7 or deferred to the first Phase 3 data-driven screens

These should be documented as soon as they are decided during implementation.

---

## Phase 2 Done Criteria

Phase 2 is complete when:

* frontend and backend foundations both run
* PostgreSQL connectivity and migrations work
* Docker-based local setup works
* CI baseline is active
* admin authentication foundation works end to end
* validation, error handling, logging, and config patterns are established
* baseline tests exist and run
* setup and environment documentation is updated
* the repository is ready for Phase 3 member and membership feature delivery

Phase 2 is not complete just because projects were scaffolded.
It is complete when the platform foundation is stable enough that feature teams can build on it without first reworking setup, auth, testing, or architecture basics.
