# phase-2-step-7-2-auth-persistence-guide.md

## Purpose

Document the backend auth persistence decisions completed in Phase 2 Step 7.2.

This file is the implementation guide for the next auth steps so backend work does not have to re-decide:

* where refresh tokens are stored
* how admin email lookup should work
* what fields must be set during login, refresh, and logout
* how refresh token rotation should be recorded
* which auth services own each part of the backend flow

---

## Final Persistence Decision

Refresh tokens are stored in a dedicated `admin_refresh_tokens` table.

Why this was chosen instead of fields on `admin_users`:

* keeps refresh token lifecycle separate from the admin profile
* supports rotation and revocation without overwriting history
* makes future multi-device sessions easier if MVP expands later
* avoids cluttering `admin_users` with token-specific fields

---

## Current Schema

## `admin_users`

Relevant auth fields:

* `Id`
* `Email`
* `NormalizedEmail`
* `PasswordHash`
* `FullName`
* `IsActive`
* `CreatedAtUtc`
* `UpdatedAtUtc`

Rules:

* `Email` remains the stored admin-facing value
* `NormalizedEmail` is the lookup value for login
* `NormalizedEmail` must be unique

Normalization rule for implementation:

* trim the incoming email
* convert it with `ToUpperInvariant()`
* compare and persist using the normalized form

---

## `admin_refresh_tokens`

Fields:

* `Id`
* `AdminUserId`
* `TokenHash`
* `ExpiresAtUtc`
* `CreatedAtUtc`
* `RevokedAtUtc`
* `ReplacedByTokenId`

Field meaning:

* `TokenHash`: hashed refresh token value, never store the raw token
* `ExpiresAtUtc`: hard expiry timestamp
* `CreatedAtUtc`: issuance timestamp
* `RevokedAtUtc`: set when the token is no longer allowed
* `ReplacedByTokenId`: points to the newer token created during successful rotation

Relationship rules:

* one `AdminUser` can have many refresh tokens
* one refresh token may point to a replacement token
* deleting an admin deletes their refresh tokens

---

## Required Runtime Behavior

## Step 7.3 Service Layer Status

The auth service layer is now implemented.

Current backend service contracts:

* `IAuthService`
* `IPasswordHasherService`
* `IJwtTokenService`
* `IRefreshTokenService`

Current backend implementations:

* `Infrastructure/Identity/AuthService.cs`
* `Infrastructure/Identity/PasswordHasherService.cs`
* `Infrastructure/Identity/JwtTokenService.cs`
* `Infrastructure/Identity/RefreshTokenService.cs`

Supporting application DTOs:

* `Application/Auth/DTOs/AuthUserDto.cs`
* `Application/Auth/DTOs/AuthTokenDto.cs`
* `Application/Auth/DTOs/LoginResultDto.cs`
* `Application/Auth/DTOs/RefreshResultDto.cs`

Supporting auth exceptions:

* `InvalidCredentialsException`
* `AdminAccountDisabledException`
* `InvalidRefreshTokenException`

Dependency injection registration:

* services are registered in `Infrastructure/DependencyInjection.cs`

Service ownership:

* `PasswordHasherService`
  * hashes admin passwords
  * verifies supplied password against stored hash
* `JwtTokenService`
  * creates signed JWT access tokens
  * sets token type and expiry values
* `RefreshTokenService`
  * generates raw refresh token secrets
  * hashes refresh token values before persistence
* `AuthService`
  * orchestrates login
  * orchestrates refresh rotation
  * revokes refresh tokens on logout
  * loads the current authenticated admin

---

## Step 7.4 Endpoint Layer Status

The backend auth endpoints are now implemented.

Current controller:

* `Api/Controllers/AuthController.cs`

Current request/response DTOs added for the HTTP layer:

* `Application/Auth/DTOs/LoginRequestDto.cs`
* `Application/Auth/DTOs/LoginResponseDto.cs`
* `Application/Auth/DTOs/RefreshResponseDto.cs`
* `Application/Auth/DTOs/LogoutResponseDto.cs`

Current validator:

* `Application/Auth/Validators/LoginRequestDtoValidator.cs`

Current API error additions:

* `UNAUTHORIZED`
* `INVALID_CREDENTIALS`
* `ACCOUNT_DISABLED`
* `INVALID_REFRESH_TOKEN`

Endpoint ownership rules:

* controllers validate request shape and coordinate HTTP behavior only
* `AuthService` still owns credential and token logic
* refresh cookie creation and clearing stay in the controller layer

Implemented endpoints:

* `POST /api/auth/login`
* `POST /api/auth/refresh`
* `POST /api/auth/logout`
* `GET /api/auth/me`

---

## Login

Backend flow:

1. normalize the incoming email
2. load the `AdminUser` by `NormalizedEmail`
3. reject inactive users
4. verify the password hash
5. create an access token
6. generate a new refresh token secret
7. hash the refresh token secret
8. store a new `admin_refresh_tokens` row
9. return the access token payload and set the refresh cookie

Data that must be written:

* `AdminUserId`
* `TokenHash`
* `CreatedAtUtc`
* `ExpiresAtUtc`
* `RevokedAtUtc = null`
* `ReplacedByTokenId = null`

Step 7.3 implementation note:

* login currently returns a service result containing:
  * access token payload
  * minimal admin user payload
  * raw refresh token for the controller to place in the HttpOnly cookie
* the raw refresh token is only returned from the service layer and is not meant for API response bodies

Step 7.4 controller note:

* `POST /api/auth/login` flattens the access token payload into the API response contract
* `POST /api/auth/login` sets the `jj_refresh_token` cookie and never returns that raw token in JSON
* known login failures are mapped through exception middleware:
  * invalid credentials -> `401 INVALID_CREDENTIALS`
  * disabled account -> `403 ACCOUNT_DISABLED`

---

## Refresh

Backend flow:

1. read the raw refresh token from the HttpOnly cookie
2. hash the raw token with the same hash algorithm used at creation
3. load the stored row by `TokenHash`
4. reject if missing, expired, or revoked
5. create the replacement refresh token
6. insert the new token row
7. mark the old token as revoked
8. set `ReplacedByTokenId` on the old row
9. issue a new access token
10. replace the cookie with the new raw refresh token

Rotation rule:

* refresh should be a single logical unit of work
* old token revocation and new token creation should be saved atomically

Recommended transaction boundary:

* wrap token lookup update plus replacement insert in one database transaction

Step 7.3 implementation note:

* the production path uses a database transaction when the provider is relational
* tests use EF InMemory, so the service skips explicit transactions there

Step 7.4 controller note:

* `POST /api/auth/refresh` reads the refresh token only from the cookie
* missing or empty refresh cookie returns `401 INVALID_REFRESH_TOKEN`
* successful refresh sets a replacement refresh cookie and returns only the new access token payload

---

## Logout

Backend flow:

1. read the refresh token from the cookie if present
2. hash it
3. find the matching stored token
4. if found and not already revoked, set `RevokedAtUtc`
5. clear the cookie in all cases

Rule:

* logout should be idempotent from the client perspective

Step 7.3 implementation note:

* logout accepts an empty or missing refresh token and returns successfully
* if the stored token is already revoked, logout does not fail

Step 7.4 controller note:

* `POST /api/auth/logout` always clears the refresh cookie
* logout returns `{ "loggedOut": true }` even when no usable cookie exists

---

## Query Guidance

Recommended lookup patterns:

* login: `AdminUsers.SingleOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail)`
* refresh: `AdminRefreshTokens.SingleOrDefaultAsync(token => token.TokenHash == tokenHash)`

Recommended validity check for refresh tokens:

* `RevokedAtUtc == null`
* `ExpiresAtUtc > nowUtc`

Current `/api/auth/me` note:

* the endpoint is protected by an admin authorization policy
* it returns `401 UNAUTHORIZED` when the request has no authenticated principal
* it returns `403 FORBIDDEN` when the token is valid but does not satisfy the admin policy
* successful `/api/auth/me` reads the admin user ID from claims populated by JWT bearer authentication

---

## Security Notes

* never log raw refresh tokens
* never log refresh token hashes unless there is a very strong diagnostic reason
* never store raw refresh tokens in the database
* never return refresh token data in API responses
* use UTC for all token timestamps

Current logging approach:

* log login failures without passwords or token material
* log token issuance, rotation, and revocation with admin user IDs only
* do not log refresh token values or hashes

---

## Cookie Handling Rules

Refresh cookie behavior implemented in the controller:

* name: `jj_refresh_token`
* `HttpOnly: true`
* `SameSite: Strict`
* `Path: /api/auth`
* `MaxAge`: aligned with refresh token lifetime
* `Secure: true` outside development or when the request is HTTPS
* `Secure: false` only for development HTTP requests

Cookie lifecycle:

* set on successful login
* replaced on successful refresh
* deleted on logout

---

## Step 7.5 Authentication Wiring Status

JWT bearer authentication and admin authorization are now wired in the API layer.

Current auth wiring location:

* `Api/Extensions/AuthenticationServiceCollectionExtensions.cs`

Current pipeline order in `Program.cs`:

1. `UseHttpsRedirection`
2. `UseHttpLogging`
3. `UseMiddleware<ExceptionHandlingMiddleware>()`
4. `UseAuthentication()`
5. `UseAuthorization()`
6. `MapControllers()`

JWT validation rules currently enforced:

* validate issuer
* validate audience
* validate signing key
* validate token lifetime
* use zero clock skew

Current authorization policy:

* policy name: `AdminOnly`
* requires an authenticated user
* requires the `Admin` role

Current protected endpoint:

* `GET /api/auth/me`

Current standardized auth middleware responses:

* `401 UNAUTHORIZED`
  * returned when bearer token is missing, invalid, or expired
* `403 FORBIDDEN`
  * returned when the token is valid but does not satisfy the admin policy

Important implementation note:

* login, refresh, and logout remain callable without bearer auth
* refresh still depends on the HttpOnly refresh cookie, not the access token

---

## Step 7.6 Frontend Login Status

The frontend login flow is now connected to the real backend auth contract.

Current frontend auth files:

* `frontend/src/features/auth/components/login-panel.tsx`
* `frontend/src/lib/auth/auth-api.ts`
* `frontend/src/lib/auth/session.ts`
* `frontend/src/lib/auth/types.ts`
* `frontend/src/lib/api/client.ts`
* `frontend/src/lib/api/error-messages.ts`

Current frontend auth API helpers:

* `loginWithPassword`
* `refreshSession`
* `logoutSession`
* `getCurrentUser`

Current frontend auth DTO alignment:

* login response now expects:
  * `accessToken`
  * `tokenType`
  * `expiresIn`
  * `expiresAtUtc`
  * `user`
* frontend user payload now matches backend:
  * `id`
  * `email`
  * `fullName`
  * `role`

Current login screen behavior:

* submits the real credentials to `POST /api/auth/login`
* uses backend validation and error codes for feedback
* stores the returned access token and user payload in frontend session state
* redirects to `/admin/dashboard` on successful login
* removes the old placeholder “auth foundation” success message

Current frontend session note:

* only the access token and user payload are stored in frontend session state
* the refresh token is never stored in JavaScript-readable storage
* Step 7.6 originally stored the access token in `window.localStorage`
* Step 7.7 replaced that transitional approach with in-memory session state
* page reloads now rehydrate through refresh plus `/api/auth/me`

Current API client note:

* authenticated requests still use the bearer token from frontend session storage
* expired stored access tokens are no longer sent automatically
* all auth requests continue to send `credentials: include` so the refresh cookie can participate in later flows

---

## Recommended Hardening Follow-Ups

These items should stay visible while Step 7.7 through Step 7.10 finish the auth foundation.

### 1. Access-token storage hardening

Current status:

* access token now uses in-memory session state instead of `localStorage`

Recommended target:

* keep the in-memory access-token state approach
* rely on `POST /api/auth/refresh` plus `GET /api/auth/me` to recover sessions after reload

Why it matters:

* in-memory access-token state reduces XSS blast radius compared with persistent browser storage

### 2. CSRF hardening for cookie-based refresh

Current status:

* refresh already uses `POST`
* refresh cookie already uses `SameSite=Strict`

Recommended next hardening:

* validate `Origin` and or `Referer` for `POST /api/auth/refresh`
* keep anti-CSRF token support as optional later work if the surface area grows

Why it matters:

* refresh relies on automatic cookie transport, so CSRF protections should be explicit even in an admin-only MVP

### 3. Refresh token reuse detection

Current status:

* refresh token rotation and revocation are implemented
* reuse detection for previously rotated tokens is not yet implemented

Recommended behavior:

* if a revoked rotated token is presented again:
  * revoke the token family
  * force re-login
  * log a security event

Why it matters:

* replay of an old refresh token can indicate token theft or session duplication

### 4. Concurrent refresh coordination

Current status:

* frontend single-flight refresh coordination is now implemented for authenticated requests

Recommended behavior:

* allow only one refresh request at a time on the frontend
* queue or replay pending authenticated work after refresh completes

Why it matters:

* parallel refresh attempts from multiple tabs can create token-rotation races and noisy forced logouts

Current implementation note:

* the frontend API client now shares one in-flight refresh promise for authenticated request recovery
* requests that hit an expired access token refresh once, rebuild the in-memory session, and retry one time before logging the admin out

### 5. Session cleanup on `401`

Current status:

* Step 7.7 now clears frontend session state on `401` and redirects protected routes back to `/login`

Required behavior:

* if refresh fails or the app receives an unrecoverable `401`:
  * clear stored access token
  * clear stored user state
  * redirect to `/login`

Why it matters:

* users should not stay stuck in a broken half-authenticated UI state

Current frontend verification:

* frontend lint passes
* frontend typecheck passes
* frontend production build passes

---

## Step 7.7 Frontend Route Protection Status

The frontend protected-route and session bootstrap baseline is now implemented.

Current frontend auth-guard files:

* `frontend/src/app/admin/layout.tsx`
* `frontend/src/features/auth/components/admin-auth-guard.tsx`
* `frontend/src/components/common/admin-sidebar.tsx`
* `frontend/src/lib/auth/session.ts`
* `frontend/src/lib/auth/auth-api.ts`
* `frontend/src/lib/api/client.ts`

Current frontend route behavior:

* all `/admin` routes are wrapped by `AdminAuthGuard`
* if an in-memory session already exists, the admin shell renders immediately
* if the page reloads without an in-memory session:
  * frontend calls `POST /api/auth/refresh`
  * frontend then calls `GET /api/auth/me`
  * frontend rebuilds the in-memory session from those results
* if bootstrap fails, the user is redirected to `/login`

Current session-storage decision:

* access token storage no longer uses `localStorage`
* current session state is now in-memory only
* page reloads depend on refresh-cookie bootstrap instead of browser token persistence

Current logout and failure behavior:

* the admin sidebar now exposes a real sign-out action
* logout clears frontend session state even if the logout request fails
* `401` API responses clear the in-memory session
* protected admin routes redirect back to `/login` after session loss

Current login-page behavior:

* `/login` now attempts session bootstrap on load
* users with a valid refresh cookie are redirected back into `/admin/dashboard`

---

## Local Browser Testing Support

Two local-development support pieces were added so real browser auth works end to end.

### Development CORS

Current backend development CORS behavior:

* `http://localhost:3000` is allowed as a credentialed frontend origin in development
* this allows the Next.js frontend to call the backend auth endpoints with `credentials: include`

Current implementation location:

* `backend/src/Api/Extensions/ServiceCollectionExtensions.cs`
* `backend/src/Api/Program.cs`
* `backend/src/Api/appsettings.Development.json`

### Development admin bootstrap

Current backend development bootstrap behavior:

* when the API starts in `Development`, it can auto-seed a local admin if one does not already exist
* bootstrap is controlled by `DevelopmentAdmin` settings in `appsettings.Development.json`

Current default local credentials:

* email: `admin@example.com`
* password: `Secret123!`
* full name: `Admin User`

Current implementation location:

* `backend/src/Api/Extensions/DevelopmentBootstrapExtensions.cs`
* `backend/src/Api/appsettings.Development.json`

Important guardrail:

* test hosts explicitly disable this bootstrap so integration tests stay isolated from local development convenience behavior

---

## Migration Workflow

From `backend/src/Api`, the intended commands are:

```powershell
dotnet ef migrations add <MigrationName> --project ..\Infrastructure\JiuJitsuAcademyMembershipApp.Infrastructure.csproj --startup-project .
dotnet ef database update --project ..\Infrastructure\JiuJitsuAcademyMembershipApp.Infrastructure.csproj --startup-project .
```

For this Step 7.2 change, the migration name is:

```txt
AddAdminRefreshTokenPersistence
```

---

## Next Step Checklist

Step 7.3 should now implement:

* no re-planning required because the service layer is already in place
* Step 7.4 should consume the existing service contracts from controllers

Step 7.4 should then implement:

* no re-planning required because the endpoint layer is already in place
* Step 7.5 should now add JWT bearer auth and authorization wiring so `/api/auth/me` and future protected routes work with real bearer token authentication

Step 7.6 should now implement:

* no re-planning required because the real frontend login flow is already in place
* Step 7.7 protected `/admin` routes, removed the transitional `localStorage` token strategy, and finalized session bootstrap failure handling
* Step 7.8 refresh coordination is now in place for authenticated request recovery

Current automated verification:

* backend build passes
* backend unit tests pass
* backend integration tests pass for:
  * login success
  * invalid credentials
  * disabled account
  * local auth endpoint CORS preflight
  * refresh rotation
  * logout cookie clearing and token revocation
  * `/api/auth/me` unauthorized response
  * `/api/auth/me` authorized success with valid admin bearer token
  * `/api/auth/me` forbidden response for a valid token without the admin role
* frontend auth unit/component tests pass for:
  * login form validation
  * login invalid-credentials feedback
  * protected route redirect when session bootstrap fails
* frontend lint passes
* frontend typecheck passes
* frontend production build passes

Step 9 auth smoke note:

* Playwright auth smoke coverage is still deferred to Step 9
* the first auth smoke scenarios to add there should be:
  * admin login success from `/login`
  * unauthenticated redirect from `/admin/dashboard` back to `/login`

---

## Done Signal

Step 7.2 is considered complete when:

* backend schema can store admin refresh token state securely
* raw refresh secrets are not persisted
* email lookup is ready for case-insensitive login
* the next auth steps can build on this model without reopening persistence decisions
