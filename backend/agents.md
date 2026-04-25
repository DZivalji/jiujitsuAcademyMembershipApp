# Backend AGENTS.md

## Scope

This file applies to the backend application.

The backend is built with:

* .NET
* ASP.NET Core Web API
* Entity Framework Core
* PostgreSQL
* AutoMapper
* DTOs
* Repository pattern only where it adds value
* Service layer
* Dependency Injection
* Unit tests and integration tests

The backend is responsible for membership management, attendance tracking, training sessions, authentication, authorization, admin operations, reporting, audit logging, and secure data access.

---

## Core Principles

Always follow these principles:

* Write clean, readable, maintainable code.
* Prefer simple solutions over clever ones.
* Follow SOLID principles.
* Follow DRY, KISS, and Separation of Concerns.
* Keep business logic out of controllers.
* Use DTOs instead of exposing entities directly.
* Validate all incoming data.
* Use async/await for database and I/O operations.
* Keep methods small and focused.
* Avoid duplicated logic.
* Use meaningful names for classes, methods, variables, DTOs, and endpoints.
* Make code easy to test.
* Do not introduce unnecessary abstractions.
* Follow existing project structure and conventions.
* Optimize for maintainability first, performance second.
* Secure by default.

---

## Architecture

Use a layered architecture:

```txt
Backend/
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
    Exceptions/
    ValueObjects/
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

  Tests/
    UnitTests/
    IntegrationTests/
```

### Dependency Rules

* Api depends on Application.
* Application depends on Domain.
* Infrastructure implements Application contracts.
* Domain should remain independent.
* Controllers must never access DbContext directly.
* Repositories must never contain UI logic.

---

## Controllers

Controllers must be thin and only coordinate requests.

* Accept request DTOs.
* Validate model state.
* Call services.
* Return correct HTTP responses.
* Use cancellation tokens where useful.
* Never contain business rules.
* Never query DbContext directly.
* Keep endpoints RESTful and predictable.
* Use shared response/error contracts when returning standardized payloads.

---

## Services

Services contain business logic.

* Enforce membership rules.
* Handle attendance workflows.
* Coordinate repositories.
* Map entities to DTOs.
* Throw domain-specific exceptions when needed.
* Be unit testable.
* Depend on interfaces.

Feature code should be organized by business area first.
Avoid growing new root technical folders in `Application/` when a feature folder is a better fit.

---

## Repository Pattern

Repositories handle persistence logic.

* Encapsulate EF Core queries.
* Use async methods.
* Use AsNoTracking for read-only queries.
* Support filtering, pagination, sorting.
* Return entities, not DTOs.
* Keep queries efficient.
* Avoid N+1 problems.

---

## Entity Framework Core

Use EF Core best practices:

* Use Fluent API configurations.
* Keep DbContext clean.
* Use migrations for schema changes.
* Add indexes where needed.
* Use explicit relationships.
* Prefer UTC timestamps.
* Avoid lazy loading unless justified.
* Avoid querying inside loops.
* Use transactions for multi-step writes when needed.
* Use concurrency tokens when appropriate.

---

## PostgreSQL

Database rules:

* Use clear table names.
* Use foreign keys.
* Use indexes for common lookups.
* Use proper data types.
* Use decimal for money.
* Keep schema normalized unless denormalization is justified.
* Never store secrets in plain text.
* Review migrations before applying.

---

## DTOs

Use DTOs for all API contracts.

* Request DTOs for input.
* Response DTOs for output.
* Never expose internal entities.
* Version DTOs if breaking API changes occur.
* Keep DTOs focused on use case.
* Place DTOs inside their feature folder when possible.

---

## AutoMapper

* Use profiles organized by feature.
* Keep mappings simple.
* Do not hide business logic in mappings.
* Test critical mappings.

---

## Validation

Validate all inputs.

* Use Data Annotations for simple rules.
* Use FluentValidation for complex rules.
* Validate IDs, dates, ranges, lengths.
* Prevent duplicate PINs.
* Prevent invalid attendance actions.
* Return consistent validation errors.

---

## Authentication & Authorization

Use secure authentication.

* JWT-based authentication for MVP.
* Role-based authorization.
* Principle of least privilege.
* Protect admin endpoints.
* Verify authorization carefully for any future member-facing endpoints.
* Never trust client-side permissions.

MVP role:

* Admin

Future roles:

* Staff
* Member

---


## API Design

Use REST conventions.

Examples:

* GET /api/members
* GET /api/members/{id}
* POST /api/members
* PUT /api/members/{id}
* PATCH /api/members/{id}/status
* POST /api/attendance/check-in
* GET /api/reports/attendance

Use pagination, filtering, sorting for list endpoints.

API versioning can be introduced later when needed.
Do not add version segments until the project has a real need for them.

---

## Error Handling

Use centralized exception middleware.

* Consistent error responses.
* Correct status codes.
* Log unexpected failures.
* Do not leak stack traces in production.

---

## Logging & Auditing

Use structured logging.

Log:

* Errors
* Warnings
* Attendance actions
* Membership changes
* Auth events
* Admin actions

Do not log secrets or sensitive values.

---

## Testing

Use:

* xUnit
* FluentAssertions
* Moq / NSubstitute
* Integration tests with real database or containers

Test:

* Services
* Validators
* Repositories
* Controllers / endpoints
* Authorization rules
* Attendance flows
* Membership expiration logic

No feature is complete without tests.

---

## Performance

* Use pagination.
* Select only required columns when possible.
* Add indexes for heavy queries.
* Cache safe read scenarios when useful.
* Measure before optimizing.

---

## Security

* Use HTTPS.
* Use secure headers where applicable.
* Hash passwords.
* Hash PINs.
* Store secrets in environment variables or secret manager.
* Sanitize inputs.
* Configure CORS correctly.
* Rate limit sensitive endpoints if needed.

---

## Dependency Injection

* Register services by extension methods.
* Use scoped lifetime for DbContext/services unless reason otherwise.
* Prefer constructor injection.
* Avoid service locator pattern.

---

## Naming Conventions

* PascalCase: classes, methods, properties.
* camelCase: locals, parameters.
* Async suffix for async methods.
* Clear feature-based names.

---

## Forbidden Practices

Do not:

* Put business logic in controllers.
* Expose entities directly.
* Use sync DB calls.
* Ignore validation.
* Swallow exceptions.
* Hardcode secrets.
* Create unnecessary abstractions.
* Duplicate logic.
* Commit dead code.

---

## Expected Agent Behavior

1. Understand task.
2. Inspect existing codebase.
3. Follow architecture.
4. Add minimal necessary changes.
5. Add/update tests.
6. Keep code readable.
7. Explain important decisions briefly.
8. Verify build passes.

---

## Definition of Done

A backend task is complete only when:

* Project builds.
* Tests pass.
* Code follows standards.
* Security considered.
* Validation included.
* API contract correct.
* Migrations added if needed.
* No obvious regressions introduced.
