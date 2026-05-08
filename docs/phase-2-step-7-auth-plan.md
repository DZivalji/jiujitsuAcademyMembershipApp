# phase-2-step-7-auth-plan.md

## Purpose

Break Step 7 of Phase 2 into smaller implementation steps for the admin authentication foundation.

This document is intended to be actionable enough that backend and frontend work can start without re-planning the flow.

Primary source step:

* `docs/phase-2-plan.md` Step 7

Related references:

* `docs/api-spec.md`
* `docs/architecture.md`
* `docs/business-rules.md`
* `docs/testing.md`

---

## Step 7 Goal

Deliver the minimum authentication and authorization foundation required for protected MVP admin access.

At the end of Step 7:

* admin login works
* protected backend endpoints can require admin auth
* frontend can establish and use an admin session
* refresh and logout flows exist at a baseline level
* the auth foundation is ready for member, membership, session, and reporting features

---

## Current Entry State

This breakdown assumes the following Phase 2 work is already complete enough to build on:

* Step 2 backend solution and project layout
* Step 3 frontend app and route structure
* Step 5 backend cross-cutting foundations
* Step 6 frontend cross-cutting foundations

Expected existing foundations:

* backend API error handling and validation shape
* backend config binding and health endpoint
* frontend API client and form validation baseline
* frontend auth utility placeholders

---

## In Scope

* backend admin login endpoint
* password hashing and credential verification
* JWT access token creation
* refresh token issuing, storage, rotation, and revocation baseline
* `/api/auth/me`, `/api/auth/refresh`, and `/api/auth/logout`
* backend admin-only authorization setup
* frontend login form connected to real backend auth
* frontend session handling aligned with backend auth contract
* protected admin route behavior in frontend
* baseline automated coverage for auth-critical flows

---

## Out Of Scope

* staff or member roles
* social login or SSO
* forgot-password or reset-password flows
* MFA
* advanced lockout or rate limiting beyond baseline notes
* full audit history implementation beyond essential auth events

---

## Recommended Delivery Sequence

1. Finalize the auth contract and config values
2. Build backend auth persistence and token services
3. Implement backend auth endpoints and authorization
4. Connect frontend login and session handling
5. Protect admin routes and session-dependent UI
6. Add auth-focused tests
7. Document final behavior and known follow-ups

---

## Detailed Breakdown

## Step 7.1 Confirm auth contract and security decisions

Goal:
Lock the auth behavior before implementation spreads across backend and frontend.

Tasks:

* confirm final request and response shapes for:
  * `POST /api/auth/login`
  * `POST /api/auth/refresh`
  * `POST /api/auth/logout`
  * `GET /api/auth/me`
* confirm access token lifetime and refresh token lifetime remain:
  * 15 minutes access token
  * 7 days refresh token
* confirm refresh token transport:
  * access token returned in JSON
  * refresh token managed via secure HttpOnly cookie
* confirm what minimal user payload is returned to the frontend
* confirm cookie naming and local development behavior

Outputs:

* stable auth contract for both apps
* no ambiguity around token transport and session expectations

Acceptance:

* backend and frontend can implement against one agreed contract

Confirmed Step 7.1 decisions:

* `POST /api/auth/login`
  * request body stays `{ "email": string, "password": string }`
  * response body returns `accessToken`, `tokenType`, `expiresIn`, `expiresAtUtc`, and `user`
  * `user` contains `id`, `email`, `fullName`, and `role`
  * successful login also sets the `jj_refresh_token` HttpOnly cookie
* `POST /api/auth/refresh`
  * request body is empty
  * refresh token is read only from the `jj_refresh_token` cookie
  * successful refresh rotates the refresh token cookie and returns a new access token payload
  * response body returns `accessToken`, `tokenType`, `expiresIn`, and `expiresAtUtc`
* `POST /api/auth/logout`
  * request body is empty
  * logout revokes the current refresh token when present
  * response body returns `{ "loggedOut": true }`
  * logout clears the refresh cookie even if the token is already missing or invalid
* `GET /api/auth/me`
  * requires a valid bearer access token
  * returns the minimal admin payload: `id`, `email`, `fullName`, `role`
* token lifetime decisions remain unchanged
  * access token: 15 minutes
  * refresh token: 7 days
* refresh cookie contract for MVP
  * name: `jj_refresh_token`
  * `HttpOnly: true`
  * `SameSite: Strict`
  * `Path: /api/auth`
  * `Secure: true` outside local development and `false` only for local `http://localhost`
  * host-only cookie by default in MVP
* frontend session expectation
  * frontend should prefer in-memory access-token storage for API calls
  * `sessionStorage` is acceptable only as a temporary fallback if bootstrap constraints require it
  * `localStorage` should be treated as a transitional implementation only and should be replaced during frontend auth hardening
  * frontend must never store the refresh token in local storage, session storage, or any JS-readable cookie
  * frontend rehydrates a session on reload through `POST /api/auth/refresh` followed by `GET /api/auth/me`

Step 7.1 exit note:

* no blocking auth contract ambiguity remains for Step 7.2 through Step 7.8

---

## Step 7.2 Prepare backend auth model and persistence

Goal:
Add the minimal backend data structures needed for admin auth.

Tasks:

* confirm or extend the `AdminUser` entity as needed
* add refresh token persistence model if not already present
* decide whether refresh tokens live:
  * on the admin user record
  * in a separate refresh token table
* add fields needed for:
  * token value hash
  * expiry
  * creation
  * revocation
  * rotation tracking where useful
* add EF Core configuration and migration updates

Outputs:

* backend auth persistence model
* database schema ready for login and refresh flows

Acceptance:

* schema can securely store admin auth state without storing raw secrets unnecessarily

Implementation decision for Step 7.2:

* keep refresh tokens in a separate `admin_refresh_tokens` table
* extend `AdminUser` with `NormalizedEmail` for case-insensitive admin login lookup
* store refresh token hash, expiry, creation time, revocation time, and replacement-token linkage
* see `docs/phase-2-step-7-2-auth-persistence-guide.md` for the implementation guide

---

## Step 7.3 Add backend auth services

Goal:
Keep auth logic out of controllers and make it testable.

Tasks:

* add password hashing and verification service
* add JWT generation service
* add refresh token generation and hashing service
* add auth application service or feature module to coordinate:
  * login
  * refresh
  * logout
  * current-user lookup
* ensure services use existing config bindings for JWT settings
* ensure logging avoids passwords, tokens, and hashes

Outputs:

* testable backend auth services
* auth logic separated from HTTP layer

Acceptance:

* controllers only coordinate requests and responses
* token and credential logic lives in dedicated services

Implementation note for Step 7.3:

* application contracts and DTOs live under `Application/Auth/`
* infrastructure implementations live under `Infrastructure/Identity/`
* see `docs/phase-2-step-7-2-auth-persistence-guide.md` for the concrete service breakdown and controller handoff expectations

---

## Step 7.4 Implement backend auth endpoints

Goal:
Expose the auth contract through real API endpoints.

Tasks:

* implement `POST /api/auth/login`
* implement `POST /api/auth/refresh`
* implement `POST /api/auth/logout`
* implement `GET /api/auth/me`
* return the standard success response envelope
* return the standard error shape for known failures
* set and clear refresh cookies correctly

Expected endpoint behavior:

* login verifies admin credentials and returns access token payload
* refresh validates refresh cookie and rotates refresh token
* logout revokes refresh token and clears cookie
* `/api/auth/me` returns the current authenticated admin user

Acceptance:

* endpoints behave according to `docs/api-spec.md`
* invalid credentials do not leak sensitive information
* refresh rotation is enforced on successful refresh

Implementation note for Step 7.4:

* `AuthController` now owns login, refresh, logout, and me endpoints
* exception middleware maps auth service failures to API error codes and HTTP statuses
* cookie handling stays in the controller layer while token logic stays in services
* Step 7.5 is still required to wire JWT bearer authentication for successful authenticated `/api/auth/me` requests

---

## Step 7.5 Add backend authentication and authorization wiring

Goal:
Make protected backend routes enforce admin access consistently.

Tasks:

* configure JWT bearer authentication
* validate issuer, audience, signing key, and token lifetime
* configure authorization policies for admin-only MVP access
* add auth middleware to the request pipeline
* protect `/api/auth/me` and later admin APIs appropriately
* keep public check-in routes unprotected

Outputs:

* backend authentication middleware and admin authorization baseline

Acceptance:

* unauthenticated requests get `401`
* non-authorized access gets `403` where applicable
* admin-only routes are consistently protected

Implementation note for Step 7.5:

* JWT bearer authentication is configured in the API layer with issuer, audience, signing key, and lifetime validation
* the `AdminOnly` authorization policy protects `/api/auth/me`
* auth middleware now returns the standard JSON error shape for `401 UNAUTHORIZED` and `403 FORBIDDEN`
* login, refresh, and logout remain public HTTP endpoints because they rely on credentials or the refresh cookie instead of an existing bearer access token

---

## Step 7.6 Connect frontend login flow to real auth

Goal:
Replace the current Step 6 placeholder behavior with a real login flow.

Tasks:

* connect the login form to `POST /api/auth/login`
* map backend error codes to user-facing messages
* store frontend session state based on the real auth response
* remove temporary placeholder notices from the login screen
* make the frontend auth utilities reflect the real backend contract

Session handling note:

* Step 6 lightweight session handling should be treated as transitional
* Step 7 should finalize the frontend session approach to match the backend access-token plus refresh-cookie model

Outputs:

* working frontend login flow
* real session state established on successful login

Acceptance:

* admin can log in from the frontend against the real backend
* invalid credentials show clear feedback

Implementation note for Step 7.6:

* `LoginPanel` now submits to the real backend login endpoint
* frontend auth utilities now match the backend `accessToken` / `expiresAtUtc` / `user` contract
* the login flow stores access-token session state and redirects into `/admin/dashboard`
* the refresh token remains cookie-only and is never stored in frontend JavaScript-accessible storage
* Step 7.7 finalized route protection and session bootstrap behavior across page reloads

---

## Step 7.7 Protect frontend admin routes and session-dependent behavior

Goal:
Make the frontend respect authenticated admin access.

Tasks:

* add protected route behavior for `/admin` routes
* decide where auth checks happen:
  * middleware
  * layout-level redirect logic
  * client bootstrap plus guarded rendering
* replace the temporary `localStorage` access-token persistence with the final safer approach:
  * prefer in-memory access-token state
  * rehydrate on reload through refresh plus `/api/auth/me`
* load current session or current user on app startup where needed
* clear frontend session state on `401` or failed refresh:
  * remove access token
  * remove cached user state
  * redirect to `/login`
* redirect unauthenticated users to `/login`
* ensure logout clears frontend session state cleanly

Outputs:

* admin route protection baseline
* session-aware frontend navigation behavior

Acceptance:

* unauthenticated users cannot use protected admin screens
* authenticated admins can refresh and remain in the protected area as expected

Implementation note for Step 7.7:

* `/admin` routes are now wrapped in a client-side auth guard that:
  * prefers the active in-memory session when available
  * rehydrates on reload through `POST /api/auth/refresh` followed by `GET /api/auth/me`
  * redirects to `/login` when bootstrap or later authenticated requests fail with `401`
* the old `localStorage` access-token persistence has been removed
* logout now clears frontend session state and returns the user to `/login`
* authenticated API requests now attempt a single coordinated refresh and one retry before the session is cleared
* local browser auth testing is unblocked with:
  * backend CORS support for `http://localhost:3000` in development
  * a development-only auto-seeded admin account configured through backend development settings

---

## Step 7.8 Standardize server-state/query usage if auth screens require it

Goal:
Avoid ad hoc data fetching once real authenticated screen state appears.

Tasks:

* evaluate whether Step 7 frontend scope now needs a shared server-state/query layer
* introduce it during Step 7 if:
  * `/api/auth/me` is used for app bootstrap
  * auth/session state depends on async server reads across multiple screens
  * protected admin layouts need consistent retry/loading/error patterns
* if refresh stays client-coordinated, prevent concurrent refresh races by:
  * allowing only one refresh request at a time
  * queueing or replaying pending authenticated requests after refresh completes
* if not introduced here, mark it as the first frontend task in Phase 3

Outputs:

* clear decision on whether shared query/server-state setup lands in Step 7 or Phase 3

Acceptance:

* the team is not left guessing when real authenticated screen data begins

Implementation note for Step 7.8:

* the current frontend auth client now coordinates refresh work through a single in-flight refresh promise
* authenticated requests retry once after a successful refresh instead of immediately forcing logout on the first expired access token response
* a broader shared query/server-state library is still deferred until Phase 3 data-driven screens expand

---

## Step 7.9 Add auth-focused automated tests

Goal:
Cover the most failure-prone auth behaviors early.

Tasks:

* backend integration tests for:
  * login success
  * invalid credential failure
  * `/api/auth/me` unauthorized
  * refresh success and failure
  * logout behavior
* backend unit tests for token and password services where practical
* frontend tests for:
  * login form validation
  * login error messaging
  * protected route redirect behavior
* note any E2E auth smoke coverage to add in Step 9 if not added now

Outputs:

* baseline automated confidence for auth foundation

Acceptance:

* critical auth paths have automated coverage
* future auth regressions are easier to catch

---

## Step 7.10 Final documentation and follow-ups

Goal:
Close the step with enough clarity for Phase 3 work.

Tasks:

* document frontend auth/session behavior
* document backend auth configuration values
* document local development notes for cookies, tokens, and login
* record deferred items such as:
  * origin or referer validation for cookie-based refresh requests as CSRF hardening
  * refresh token reuse detection with token-family revocation and forced re-login
  * concurrent refresh coordination if not fully landed in Step 7.8
  * rate limiting
  * forgot password
  * lockout
  * staff/member roles
  * MFA
* explicitly record whether the frontend query/state layer was finalized here or deferred

Outputs:

* auth foundation is documented, not only implemented

Acceptance:

* a teammate can understand how auth works without reverse-engineering the code

---

## Suggested Work Split

### Backend-first block

1. Step 7.1
2. Step 7.2
3. Step 7.3
4. Step 7.4
5. Step 7.5

### Frontend block

1. Step 7.6
2. Step 7.7
3. Step 7.8

### Quality and wrap-up block

1. Step 7.9
2. Step 7.10

---

## Suggested Milestones

### Milestone 1 - Backend Auth Working

Includes:

* Step 7.1 through Step 7.5

Result:

* backend can authenticate an admin and protect routes

### Milestone 2 - Frontend Auth Working

Includes:

* Step 7.6 through Step 7.8

Result:

* admin can log in through the frontend and reach protected admin routes

### Milestone 3 - Auth Foundation Hardened

Includes:

* Step 7.9
* Step 7.10

Result:

* auth behavior is tested, documented, and ready for Phase 3 feature work

---

## Risks And Watchouts

* mixing temporary and final session strategies can create cleanup debt
* keeping access tokens in `localStorage` increases XSS blast radius until the frontend moves to in-memory session handling
* storing raw refresh tokens would create avoidable security risk
* poorly defined cookie behavior can cause local development confusion
* cookie-based refresh without explicit origin or referer validation leaves CSRF hardening partially deferred even with `SameSite=Strict`
* backend auth can appear complete before frontend protected-route behavior is actually reliable
* concurrent refresh requests from multiple tabs can create token-rotation races unless the frontend coordinates refresh work
* delaying the query/state decision too long can lead to scattered authenticated fetch logic

---

## Done Criteria

Step 7 is complete when:

* backend auth endpoints work according to the agreed contract
* JWT auth and admin authorization are enforced correctly
* frontend login works against the real backend
* protected admin routes are blocked when unauthenticated
* refresh and logout flows are in place at baseline level
* auth-critical tests exist and pass
* deferred auth/security enhancements are explicitly documented
