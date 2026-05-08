# architecture.md

## Purpose

This document defines the high-level architecture for the Jiu Jitsu academy membership system.

The goal is to create a clean, maintainable, testable system that supports member management, memberships, training sessions, PIN-based check-in, attendance tracking, dashboards, and future growth.

---

## Architecture Goals

* Keep frontend and backend responsibilities clearly separated
* Keep business logic out of UI components and controllers
* Make the system easy to test
* Make features small and maintainable
* Protect security-sensitive flows such as login and PIN check-in
* Support future features without major redesign
* Keep the MVP simple but not sloppy

---

## Proposed Stack

## Frontend

* Next.js
* React
* TypeScript
* Tailwind CSS
* shadcn/ui or similar component system
* Playwright for end-to-end tests
* Component/unit testing where useful

## Backend

* .NET
* ASP.NET Core Web API
* Entity Framework Core
* DTOs
* AutoMapper if useful
* Repository pattern only where it adds value
* Service layer for business logic
* Dependency Injection
* Unit and integration tests

## Database

* PostgreSQL is the selected database for MVP
* Use migrations for schema changes
* Store dates consistently in UTC

## DevOps

* Docker for local development
* Docker Compose for frontend, backend, and database
* GitHub Actions for CI
* Separate environment configuration for local, test, staging, and production

---

## High-Level System Overview

```txt
User / Admin
        |
        v
Frontend: Next.js Web App
        |
        | HTTPS / JSON API
        v
Backend: ASP.NET Core Web API
        |
        v
Database: PostgreSQL
```

The frontend is responsible for user experience, routing, forms, client-side validation, and calling backend APIs.

The backend is responsible for business rules, authentication, authorization, validation, persistence, security, and audit-sensitive operations.

The database is the source of truth for members, memberships, sessions, attendance, users, roles, and audit data.

---

## Repository Structure

Recommended root structure:

```txt
/
  frontend/
    AGENTS.md
    src/

  backend/
    AGENTS.md
    src/
    tests/

  docs/
    plan.md
    mvp-scope.md
    architecture.md
    business-rules.md
    api-spec.md
    testing.md

  docker-compose.yml
  .github/
    workflows/

  AGENTS.md
  README.md
```

---

## Frontend Responsibilities

The frontend should handle:

* Public/admin routing
* Login screens
* Member list UI
* Member profile UI
* Membership management screens
* Training session screens
* PIN check-in screen
* Dashboard pages
* Form validation for user feedback
* Loading, empty, error, and success states
* Responsive layout
* Accessibility basics

The frontend should not:

* Decide if a membership is valid
* Decide if check-in is allowed
* Store sensitive secrets
* Trust client-side validation as final validation
* Expose internal database structure

---

## Backend Responsibilities

The backend should handle:

* Authentication
* Authorization
* Business rules
* Membership status calculation
* PIN verification
* Duplicate check-in prevention
* Attendance creation and correction
* Data validation
* Database access
* Audit logging
* Error response formatting
* Rate limiting / lockout where needed

The backend should not:

* Return database entities directly
* Put business logic inside controllers
* Trust frontend input blindly
* Expose hashed PINs, password hashes, or sensitive internal fields

---

## Backend Layering

Recommended backend structure:

```txt
backend/
  src/
    Api/
      Controllers/
      Middleware/
      Filters/
      Extensions/
      Responses/
      Errors/

    Application/
      Members/
        Commands/
        Queries/
        DTOs/
        Validators/
      Memberships/
        Commands/
        Queries/
        DTOs/
        Validators/
      Attendance/
        Commands/
        Queries/
        DTOs/
        Validators/
      Sessions/
        Commands/
        Queries/
        DTOs/
        Validators/
      Dashboard/
        Commands/
        Queries/
        DTOs/
        Validators/
      Common/

    Domain/
      Entities/
      Enums/
      ValueObjects/
      Exceptions/
      Common/

    Infrastructure/
      Persistence/
        AppDbContext.cs
        Configurations/
        Migrations/
      Repositories/
      Identity/
      Services/
      Configurations/

  tests/
    UnitTests/
    IntegrationTests/
```

## Layer Rules

* `Api` receives HTTP requests and returns HTTP responses
* `Application` contains use cases and service orchestration, organized by feature first
* `Domain` contains core business concepts and rules
* `Infrastructure` contains database, identity, and external integrations
* Controllers should stay thin
* Business logic belongs in services/domain rules
* Infrastructure should not leak into frontend or API response shapes
* Shared API response and error contracts should live in `Api/Responses` and `Api/Errors`

---

## Frontend Structure

Recommended frontend structure:

```txt
frontend/
  src/
    app/
      login/
      dashboard/
      members/
      sessions/
      check-in/
    tests/
      e2e/
      components/

    components/
      ui/
      layout/
      forms/
      members/
      sessions/
      attendance/
      dashboard/

    features/
      auth/
      members/
      memberships/
      sessions/
      attendance/
      dashboard/

    lib/
      api/
      validation/
      utils/
      constants/

    types/
```

## Frontend Rules

* Keep route files small
* Move reusable UI into components
* Move feature-specific logic into `features/`
* Use typed API clients
* Use shared validation schemas where practical
* Always handle loading, empty, success, and error states
* Keep forms accessible and easy to use

---

## API Boundary

The API is the contract between frontend and backend.

Rules:

* Use DTOs for all request and response models
* Do not expose database entities directly
* Use consistent error response format
* Use pagination for list endpoints
* Use filtering and sorting conventions consistently
* Use UTC dates in API responses
* Keep routes under `/api` by default
* Introduce explicit versioning later if the API needs breaking changes

Example API areas:

```txt
/api/auth
/api/members
/api/memberships
/api/membership-plans
/api/sessions
/api/attendance
/api/dashboard
/api/reports
```

---

## Authentication And Authorization

Recommended MVP approach:

* Admin login with email and password
* Secure password hashing
* JWT-based authentication
* Role-based authorization
* Protected backend endpoints
* Protected frontend admin routes
* Access token returned in JSON and sent as a bearer token
* Refresh token stored only in an HttpOnly cookie and rotated on refresh
* Frontend session recovery handled through `/api/auth/refresh` plus `/api/auth/me`, not by exposing refresh tokens to JavaScript

Roles:

* Admin

Optional future role:

* Staff
* Member

Authorization should always be enforced on the backend, not only in the frontend UI.

Session boundary rules:

* Backend owns credential verification, token issuance, refresh rotation, and logout revocation
* Frontend may cache the short-lived access token for API calls, but must never persist the refresh token in client-readable storage
* Local development may temporarily disable the cookie `Secure` flag for `http://localhost`, but deployed environments must keep secure cookies enabled

---

## PIN Check-In Architecture

PIN check-in is a security-sensitive and business-critical flow.

Recommended flow:

```txt
Member enters PIN
        |
        v
Frontend sends PIN + session ID to backend
        |
        v
Backend verifies PIN hash
        |
        v
Backend checks active membership
        |
        v
Backend checks duplicate attendance
        |
        v
Backend creates attendance record
        |
        v
Frontend shows success or failure message
```

Rules:

* Never store PINs as plain text
* Backend performs final validation
* Prevent duplicate check-ins per session
* Return safe error messages
* Consider rate limiting failed PIN attempts
* Log suspicious repeated failures if needed

---

## Domain Model Overview

Initial core entities:

* AdminUser
* AdminRefreshToken
* Member
* MembershipPlan
* Membership
* TrainingSession
* Attendance

Example relationships:

```txt
Member 1..many Memberships
Membership many..1 MembershipPlan
TrainingSession 1..many Attendances
Member 1..many Attendances
AdminUser 1..many AdminRefreshTokens
AdminUser 1..many Attendance corrections
```

Starter schema baseline notes:

* Member PINs are designed for hashed storage plus a separate lookup hash so PIN verification and uniqueness checks can stay secure.
* Membership stores a plan name and price snapshot so history stays stable even when a plan changes later.
* Attendance uses a voidable history model instead of destructive deletes and can record which admin corrected a record.
* Member soft delete is represented with `DeletedAtUtc` so historical memberships and attendance can remain intact.

The domain model should continue to be refined in `business-rules.md` and future data model documentation as feature behavior is added.

---

## Data And Time Handling

Rules:

* Store timestamps in UTC
* Convert to local display time in the frontend
* Define the academy timezone explicitly as configuration
* Date range filters should be clear and predictable
* Avoid mixing local date logic across frontend and backend

Academy timezone decision:

```txt
Set a single canonical academy timezone in configuration.
Do not hardcode a timezone in application logic until the real academy timezone is confirmed.
```

---

## Validation Strategy

Validation should happen in multiple layers:

## Frontend

* Required fields
* Format checks
* Friendly user feedback
* Prevent obvious mistakes before submit

## Backend

* Required fields
* Business rules
* Authorization rules
* Data integrity checks
* Duplicate prevention

## Database

* Required columns
* Unique constraints
* Foreign keys
* Indexes

Frontend validation improves usability.
Backend validation protects the system.
Database constraints protect the data.

---

## Error Handling

Use a consistent error response shape.

Example:

```json
{
  "error": {
    "code": "MEMBERSHIP_EXPIRED",
    "message": "This membership is expired.",
    "details": []
  }
}
```

Rules:

* Do not expose stack traces to users
* Log technical errors on the backend
* Return user-friendly messages to the frontend
* Use stable error codes for known business failures
* Handle validation errors consistently

---

## Logging And Observability

MVP baseline:

* Log backend errors
* Log authentication failures carefully
* Log important business actions
* Include correlation/request IDs if practical

Sensitive values must never be logged:

* passwords
* password hashes
* PINs
* PIN hashes
* tokens
* private environment variables

---

## Testing Architecture

Testing should be layered.

## Backend Tests

* Unit tests for business rules and services
* Integration tests for API endpoints and database behavior
* Tests for membership status rules
* Tests for PIN verification/check-in rules
* Tests for duplicate attendance prevention

## Frontend Tests

* Component tests for important forms and UI states
* API mocking where useful
* Accessibility-oriented checks for forms

## E2E Tests With Playwright

Critical workflows:

* Admin login
* Create member
* Assign membership
* Renew membership
* Create session
* PIN check-in
* Duplicate check-in blocked
* Expired member blocked
* Protected route access

---

## Docker Architecture

Recommended local Docker Compose services:

```txt
frontend
backend
database
```

Optional later services:

```txt
maildev
redis
observability tools
```

Docker should make onboarding easier, not hide bad setup.

Local development should still document how to run each app directly when needed.

---

## CI/CD Baseline

Use GitHub Actions for CI.

Minimum checks:

* backend build
* backend unit tests
* backend integration tests if environment supports it
* frontend install
* frontend type check
* frontend lint
* frontend tests
* Playwright tests for critical flows when practical

Do not deploy if the main checks fail.

---

## Security Baseline

* Use HTTPS in deployed environments
* Hash passwords securely
* Hash member PINs
* Do not expose secrets to the frontend
* Use environment variables for secrets
* Validate all incoming data
* Protect admin endpoints
* Avoid overly broad CORS rules
* Add rate limiting for auth and PIN endpoints when needed
* Audit sensitive changes

---

## Performance Baseline

MVP should optimize for practical daily usage:

* Fast member search
* Fast check-in flow
* Indexed database fields for common queries
* Paginated lists
* Avoid loading huge datasets into the frontend
* Keep dashboard queries efficient

Recommended indexes:

* member name/search fields
* member status
* member normalized email/phone
* membership member/status/end date
* session date/time
* attendance session/member pair

---

## Future Growth Considerations

The architecture should allow future features such as:

* member self-service portal
* online payments
* email reminders
* mobile app
* public booking
* multi-location support
* advanced reporting
* integrations

Do not build these in MVP, but avoid choices that make them impossible later.

---

## Architecture Decision Rules

When making architecture decisions:

* Prefer boring, reliable technology
* Keep the MVP simple
* Do not over-engineer abstractions
* Document important decisions
* Choose clarity over cleverness
* Optimize for maintainability and testability
* Refactor when duplication becomes harmful

---

## Done Criteria

The architecture is ready when:

* frontend/backend/database responsibilities are clear
* backend layers are defined
* frontend structure is defined
* API boundary is documented
* auth and PIN check-in flow are understood
* validation and error handling approach is defined
* testing approach is aligned with the architecture
* Docker and CI expectations are documented
* future growth is considered without over-scoping the MVP
