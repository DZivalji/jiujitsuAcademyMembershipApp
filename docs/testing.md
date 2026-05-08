# testing.md

## Purpose

Define the testing strategy for the Jiu Jitsu academy membership system.

This document describes how quality will be verified across backend, frontend, and end-to-end workflows during MVP and later phases.

---

## Testing Goals

* protect critical business rules
* prevent regressions
* verify API and UI behavior
* support confident releases
* keep tests practical, reliable, and maintainable

---

## Testing Principles

* test behavior, not implementation details
* prioritize critical workflows first
* keep tests reliable and readable
* use faster tests more often than slower tests
* add regression coverage for real bugs
* avoid flaky tests and fix them quickly

---

## Test Layers

### 1. Backend Unit Tests

Focus:

* membership status logic
* renewal rules
* PIN validation rules
* duplicate check-in prevention logic
* session validation rules
* validators and pure business rules

Guidelines:

* no real database
* no network calls
* fast and deterministic

---

### 2. Backend Integration Tests

Focus:

* auth endpoints
* authorization behavior
* member CRUD endpoints
* membership workflows
* session endpoints
* attendance and check-in behavior
* database persistence and constraint enforcement
* validation and error response shape

Guidelines:

* use a real test database
* reset state between tests
* verify real HTTP behavior

---

### 3. Frontend Unit / Component Tests

Focus:

* form validation
* loading, empty, and error states
* conditional UI by auth state
* dashboard cards and key admin screens
* reusable components with meaningful logic

Guidelines:

* test user-visible behavior
* prefer accessible queries
* keep tests focused

---

### 4. End-To-End Tests

Critical MVP flows:

* admin login
* protected route requires auth
* create member
* edit member
* assign membership
* renew membership
* pause membership
* create session
* PIN check-in success
* PIN check-in blocked when expired
* duplicate check-in blocked
* capacity-full check-in blocked
* dashboard loads key data

Guidelines:

* cover the highest-value flows only
* use predictable test data
* avoid fragile selectors

---

## MVP Coverage Priorities

Highest priority:

* JWT auth flow
* member creation and update
* membership assignment and renewal
* PIN-based check-in
* duplicate attendance prevention
* expired or paused membership blocking
* session capacity enforcement
* dashboard summary data
* CSV report export

Lower priority:

* trivial DTO mapping
* static UI with no logic
* low-risk cosmetic behavior

---

## Test Data Strategy

Use controlled test data.

Recommended entities:

* admin user
* active member
* expired member
* paused member
* active membership
* expired membership
* sample session with available capacity
* sample session at full capacity

---

## Security Testing Baseline

Include tests for:

* unauthorized requests return `401`
* admin-only access is enforced
* invalid or expired JWT is rejected
* PIN failure responses are safe
* password hashes and PIN hashes are never returned
* invalid payloads return consistent validation errors

---

## Regression Policy

When a bug is found:

1. reproduce it
2. add an automated test when practical
3. fix the bug
4. verify the new test passes

---

## CI Expectations

Minimum automated checks:

1. backend build
2. backend unit tests
3. backend integration tests when practical in CI
4. frontend lint
5. frontend type check
6. frontend unit/component tests
7. Playwright smoke tests or critical E2E flows

Current Phase 2 baseline:

* `Backend CI` runs backend restore, build, unit tests, and integration tests
* `Frontend CI` runs frontend install, lint, typecheck, unit tests, production build, and Playwright auth smoke coverage
* frontend CI provisions PostgreSQL and applies backend EF Core migrations before the Playwright smoke flow

---

## Done Criteria

The testing strategy is ready when:

* each test layer has a clear purpose
* critical MVP workflows are identified
* security-sensitive flows are covered by plan
* CI quality gates are defined
* regression expectations are documented
