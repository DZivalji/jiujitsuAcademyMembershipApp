# Testing AGENTS.md

## Purpose

Define the testing strategy for the Jiu Jitsu academy membership system.

The goal is to prevent regressions, validate business rules, protect critical workflows, and support confident releases.

Testing is part of development, not a final phase only.

---

## Testing Principles

* Test behavior, not implementation details.
* Prioritize critical business flows first.
* Keep tests reliable, readable, and fast.
* Prefer many focused tests over a few giant tests.
* Fix flaky tests immediately.
* Bugs should produce regression tests.
* Automation should support developers, not slow them down unnecessarily.
* Manual exploratory testing still has value.

---

## Testing Pyramid

Use a balanced strategy:

```txt
           E2E Tests
      Integration Tests
         Unit Tests
```

### Interpretation

* Unit tests = most numerous, fastest
* Integration tests = verify boundaries and real interactions
* E2E tests = fewer, highest-value user journeys

---

## Test Layers

## 1. Backend Unit Tests

Purpose:

Validate business logic in isolation.

Examples:

* Membership status calculation
* Renewal rules
* Pause/resume rules
* Duplicate check-in detection logic
* Session validation rules
* Role authorization policies
* Date/time rule helpers
* DTO validators

Guidelines:

* No real database
* No network calls
* Fast execution
* Deterministic inputs/outputs

Recommended tools:

* xUnit
* FluentAssertions
* Moq or equivalent only when needed

---

## 2. Backend Integration Tests

Purpose:

Verify real application behavior across layers.

Examples:

* API endpoint returns correct response
* Authentication works
* Authorization blocks forbidden access
* Database persistence works
* Migrations apply correctly
* Duplicate attendance prevented at DB + API level
* Validation errors return expected shape

Guidelines:

* Use test database
* Use realistic HTTP requests
* Reset state between tests
* Test important paths, not every tiny variation

Recommended tools:

* ASP.NET Core Test Host / WebApplicationFactory
* Testcontainers or Docker DB
* PostgreSQL test instance

---

## 3. Frontend Unit / Component Tests

Purpose:

Verify UI logic and rendering behavior.

Examples:

* Form validation messages
* Loading states
* Error states
* Search/filter interactions
* Conditional UI by authorization state
* Reusable components render correctly
* Dashboard cards display expected values

Guidelines:

* Test user-visible behavior
* Prefer accessible selectors
* Avoid over-mocking everything
* Keep component tests focused

Recommended tools:

* Vitest or Jest
* React Testing Library
* user-event

---

## 4. End-To-End Tests (Playwright)

Purpose:

Verify critical workflows in a real browser environment.

These tests provide the highest confidence for releases.

### Critical MVP Flows

* Admin login
* Protected route requires auth
* Create member
* Edit member
* Assign membership
* Renew membership
* Pause membership
* Create session
* PIN check-in success
* PIN check-in blocked when expired
* Duplicate check-in blocked
* Dashboard loads key data
* Search member and open profile

### Guidelines

* Cover critical journeys only
* Keep flows realistic
* Avoid fragile selectors
* Seed predictable test data
* Use page objects or reusable helpers where useful
* Failures should be easy to debug

Recommended tool:

* Playwright

---

## Suggested Repository Structure

```txt
frontend/
  tests/
    e2e/
    components/
    fixtures/
    utils/

backend/
  tests/
    UnitTests/
    IntegrationTests/
```

---

## Naming Conventions

Use clear names that describe behavior.

Examples:

```txt
Should_Create_Attendance_When_Pin_And_Membership_Are_Valid
Should_Block_CheckIn_When_Membership_Is_Expired
Should_Show_Error_When_Login_Fails
should allow admin to create member
```

Names should explain expected outcome.

---

## Test Data Strategy

Use controlled test data.

Preferred approaches:

* Builders / factories
* Seed scripts
* Fixtures
* Isolated per-test setup

Avoid:

* Hidden shared state
* Depending on production-like random data
* Tests relying on execution order

Example entities to seed:

* admin user
* active member
* expired member
* paused member
* sample sessions

---

## Environment Strategy

## Local Development

Developers should be able to run:

* backend unit tests quickly
* frontend tests quickly
* Playwright locally when needed
* integration tests via Docker/test containers

## CI Pipeline

Minimum automated checks on pull request:

1. Backend build
2. Backend unit tests
3. Backend integration tests (if practical in CI)
4. Frontend install/build
5. Frontend lint
6. Frontend type check
7. Frontend tests
8. Playwright smoke tests or critical flows

---

## Coverage Priorities

Do not chase percentage blindly.

Prioritize coverage for:

* Membership lifecycle logic
* PIN verification flow
* Attendance rules
* Authorization rules
* Expiry calculations
* Critical forms
* Dashboard data loading

Lower priority:

* Simple DTO mapping
* Trivial getters/setters
* Static presentational components with no logic

---

## Regression Testing Policy

When a bug is found:

1. Reproduce it.
2. Add automated test when practical.
3. Fix bug.
4. Ensure test passes.
5. Check related areas for similar issues.

This prevents repeat failures.

---

## Flaky Test Policy

Flaky tests reduce trust.

If a test is flaky:

* Investigate immediately
* Fix timing/state issue
* Improve selectors or setup
* Quarantine temporarily only if necessary
* Do not ignore recurring flakes

---

## Security Testing Baseline

Include tests for:

* Unauthorized access blocked
* Admin-only access enforced
* Invalid or expired JWT rejected
* PIN failure responses safe
* Sensitive fields not returned by API
* Input validation rejects invalid payloads

---

## Performance Testing (Lightweight MVP)

Basic checks:

* Member search remains responsive with realistic data volume
* Dashboard loads acceptably fast
* Check-in flow remains fast during peak usage
* No obvious N+1 database issues on key endpoints

Formal load testing can expand later.

---

## Accessibility Testing

Minimum expectations:

* Labels for inputs
* Keyboard navigation works
* Buttons clearly named
* Error messages understandable
* Reasonable contrast in UI theme

Use automated checks where useful, plus manual review.

---

## Release Readiness Checklist

Before release:

* Critical E2E tests pass
* High-priority bugs resolved
* No known blocker regressions
* Auth flows verified
* Check-in flow verified
* Database migrations validated
* Smoke test completed on deployed environment

---

## Metrics To Watch

Useful quality indicators:

* Test pass rate
* Build success rate
* Flaky test count
* Production bug count
* Mean time to fix regressions
* Release confidence trend

---

## Recommended Initial Test Set

If time is limited, automate these first:

1. Login success/failure
2. Create member
3. Assign membership
4. Expired membership blocked from check-in
5. Valid member check-in succeeds
6. Duplicate check-in blocked
7. Protected route blocked when logged out
8. Membership renewal updates status correctly

---

## Done Criteria

Testing strategy is ready when:

* Each test layer has a clear purpose
* Critical workflows are identified
* CI checks are defined
* Test structure is agreed
* Regression policy is defined
* Quality gates for release are defined
