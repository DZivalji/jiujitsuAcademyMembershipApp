# api-spec.md

## Purpose

Define the initial API contract for the Jiu Jitsu academy membership system.

This document provides endpoint direction, request/response conventions, authentication rules, error formats, and core resource definitions for MVP implementation.

The API is the contract between frontend and backend.

---

## API Principles

* Use REST-style JSON APIs for MVP.
* Keep naming consistent and predictable.
* Use nouns for resources.
* Use HTTP methods correctly.
* Validate all input on the backend.
* Never expose internal entities directly.
* Use DTOs for requests and responses.
* Return consistent error shapes.
* Use pagination for list endpoints.
* Use UTC timestamps.
* Protect sensitive endpoints with authentication and authorization.

---

## Base Conventions

## Base URL

```txt
/api
```

Endpoint notation note:

* Endpoint sections below are written relative to the `/api` base URL
* Example: `POST /auth/login` resolves to the runtime path `POST /api/auth/login`
* The refresh cookie `Path` uses the full runtime prefix, so it is `/api/auth`

## Content Type

```txt
application/json
```

## Timestamp Format

ISO 8601 UTC.

Example:

```txt
2026-04-25T09:30:00Z
```

---

## Authentication Model

Recommended MVP:

* Admin login with email + password
* JWT-based authentication
* Access token lifetime: 15 minutes
* Refresh token lifetime: 7 days
* Role-based authorization on protected routes
* Access token returned in JSON and sent in the `Authorization` header as a bearer token
* Refresh token stored only in a secure HttpOnly cookie named `jj_refresh_token`
* Frontend must never store the refresh token in local storage, session storage, or any JS-readable cookie
* Frontend session bootstrap should recover access through `POST /api/auth/refresh`, then load the admin user through `GET /api/auth/me`

Protected endpoints require authenticated user.
Clients should send the JWT bearer token in the `Authorization` header.
Refresh token should be stored in a secure HttpOnly cookie.
Refresh tokens should be stored securely in the database, rotated on refresh, and revoked on logout.

Roles:

* Admin

---

## Standard Success Response

Single resource example:

```json
{
  "data": {
    "id": "123",
    "name": "Example"
  }
}
```

List example:

```json
{
  "data": [],
  "meta": {
    "page": 1,
    "pageSize": 20,
    "total": 0
  }
}
```

---

## Standard Error Response

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "One or more fields are invalid.",
    "details": [
      {
        "field": "email",
        "message": "Email is required."
      }
    ]
  }
}
```

---

## Pagination / Filtering / Sorting

Recommended query parameters:

```txt
?page=1&pageSize=20&search=john&sort=name&direction=asc
```

Rules:

* Default page size should be safe.
* Enforce maximum page size.
* Search behavior should be documented per endpoint.
* Invalid sort fields should return validation error.

---

# Endpoints

---

# 1. Auth

## POST /auth/login

Authenticate admin user.

### Request

```json
{
  "email": "admin@example.com",
  "password": "secret"
}
```

### Response

```json
{
  "data": {
    "accessToken": "jwt-token",
    "tokenType": "Bearer",
    "expiresIn": 900,
    "expiresAtUtc": "2026-04-25T09:45:00Z",
    "user": {
      "id": "u1",
      "email": "admin@example.com",
      "fullName": "Admin User",
      "role": "Admin"
    }
  }
}
```

MVP behavior:

* Response body contains the access token payload
* Response also sets the `jj_refresh_token` HttpOnly cookie
* Email lookup is case-insensitive
* Invalid credentials must return the same safe error regardless of whether the email exists

### Errors

* INVALID_CREDENTIALS
* ACCOUNT_DISABLED

---

## POST /auth/refresh

Issue a new access token using a valid refresh token.

MVP note:

* Refresh token is read from the secure HttpOnly cookie
* Refresh token rotation happens on successful refresh

### Request

No request body.

### Response

```json
{
  "data": {
    "accessToken": "new-jwt-token",
    "tokenType": "Bearer",
    "expiresIn": 900,
    "expiresAtUtc": "2026-04-25T10:00:00Z"
  }
}
```

Rules:

* Successful refresh rotates the refresh token and resets the `jj_refresh_token` cookie
* Missing, expired, revoked, or invalid refresh tokens return `401`
* Refresh failure responses must not reveal which token condition failed

---

## POST /auth/logout

Logout by invalidating the client-side JWT session.

MVP note:

* Client removes the stored access token on logout
* Server revokes the stored refresh token on logout

### Request

No request body.

### Response

```json
{
  "data": {
    "loggedOut": true
  }
}
```

Rules:

* Logout clears the `jj_refresh_token` cookie even if the cookie is already missing or invalid
* Frontend should always clear local auth state after a logout attempt completes

---

## GET /auth/me

Return current authenticated user.

### Response

```json
{
  "data": {
    "id": "u1",
    "email": "admin@example.com",
    "fullName": "Admin User",
    "role": "Admin"
  }
}
```

Rules:

* Requires a valid bearer access token
* Returns `401` when the access token is missing, expired, or invalid

## Auth Cookie Contract

Refresh cookie for MVP:

* Name: `jj_refresh_token`
* Purpose: carries the opaque refresh token, never exposed to frontend JavaScript
* `HttpOnly`: `true`
* `SameSite`: `Strict`
* `Path`: `/api/auth`
* `Secure`: `true` outside local development, `false` only for local `http://localhost` development
* Domain: not explicitly set in MVP so the cookie stays host-only
* Lifetime: 7 days, aligned with refresh token expiry

Cookie lifecycle:

* Set on successful `POST /api/auth/login`
* Rotated on successful `POST /api/auth/refresh`
* Cleared on `POST /api/auth/logout`

## Frontend Session Expectations

* Frontend may keep the access token in memory for authenticated API calls
* Frontend should not persist the refresh token anywhere client-readable
* On app reload without a valid in-memory access token, frontend should call `POST /api/auth/refresh`
* After refresh succeeds, frontend should call `GET /api/auth/me` to hydrate the current admin session
* If refresh fails, frontend should clear auth state and redirect to `/login`

## Local Development Notes

* Frontend requests that rely on the refresh cookie must use `credentials: include`
* Backend CORS must allow credentials from the configured frontend origin
* The non-secure refresh cookie exception is for local development only and must not carry into deployed environments

---

# 2. Members

## MVP Member Fields

API responses may include:

* id
* firstName
* lastName
* email
* phone
* dateOfBirth
* notes when authorized for admin-only use
* status
* createdAt
* updatedAt

Rules:

* firstName is required
* lastName is required
* PIN is required on create/reset flows and must be unique
* PIN must never be returned in API responses
* notes are internal-only fields
* Status values are `Active`, `ExpiringSoon`, `Expired`, `Paused`, `Suspended`, and `Inactive`
* Email must be unique when provided
* Phone should be unique when provided
* Create/update flows may return a non-blocking duplicate warning when similar names, contact data, or date of birth already exist
* Auto-merge is not supported in MVP

---

## GET /members

List members with pagination, search, and filters.

### Query Examples

```txt
?page=1&pageSize=20&search=ivan&status=active
```

### Response Item Example

```json
{
  "id": "m1",
  "firstName": "Ivan",
  "lastName": "Horvat",
  "status": "Active",
  "membershipStatus": "Active"
}
```

---

## POST /members

Create member.

### Request

```json
{
  "firstName": "Ivan",
  "lastName": "Horvat",
  "email": "ivan@example.com",
  "phone": "+385...",
  "pin": "1234",
  "dateOfBirth": "1998-06-12",
  "notes": "Prefers evening classes"
}
```

---

## GET /members/{id}

Get member profile.

### Response Includes

* basic details
* current membership summary
* recent attendance summary

---

## PUT /members/{id}

Update member details.

---

## PATCH /members/{id}/status

Change member status.

### Request

```json
{
  "status": "Inactive"
}
```

---

## POST /members/{id}/reset-pin

Reset member PIN.

### Request

```json
{
  "newPin": "1234"
}
```

Rules:

* Authorized admin only
* PIN must not be returned later

---

# 3. Membership Plans

## GET /membership-plans

List plans.

## POST /membership-plans

Create plan.

## PUT /membership-plans/{id}

Update plan.

## PATCH /membership-plans/{id}/status

Activate/deactivate plan.

---

# 4. Memberships

## POST /members/{id}/memberships

Assign membership to member.

### Request

```json
{
  "planId": "plan1",
  "startDate": "2026-05-01",
  "endDate": "2026-06-01"
}
```

---

## POST /memberships/{membershipId}/renew

Renew active or previous membership.

Rules:

* If membership is active and not expired, extend the current end date
* If membership is expired, create a new membership period
* If no membership exists, create a new membership period

---

## POST /memberships/{membershipId}/pause

Pause membership.

### Request

```json
{
  "from": "2026-05-10",
  "to": "2026-05-20"
}
```

Rules:

* Minimum pause duration is 7 days
* Maximum single pause duration is 30 days
* Maximum total paused days per membership is 60 days
* Pause cannot be backdated in MVP
* Only active memberships can be paused
* Pause extends the membership end date by the paused duration

---

## POST /memberships/{membershipId}/resume

Resume a paused membership.

Rules:

* Admin may resume a pause early
* Resume recalculates the remaining membership period consistently

---

## POST /memberships/{membershipId}/cancel

Cancel membership.

---

## GET /members/{id}/memberships

Membership history.

---

# 5. Sessions

## GET /sessions

List sessions.

### Query Examples

```txt
?from=2026-05-01&to=2026-05-31
```

---

## POST /sessions

Create session.

### Request

```json
{
  "title": "No-Gi Fundamentals",
  "startsAt": "2026-05-01T18:00:00Z",
  "endsAt": "2026-05-01T19:00:00Z",
  "capacity": 30
}
```

Rules:

* Capacity is part of MVP
* Admin can edit session capacity
* Check-in should be blocked when capacity is reached

---

## GET /sessions/{id}

Get session details.

---

## PUT /sessions/{id}

Update session.

---

## PATCH /sessions/{id}/cancel

Cancel session.

---

# 6. Attendance / Check-In

## POST /attendance/check-in

Rules:

* Member PIN must be unique among active members.
* If uniqueness is violated, check-in must fail safely and require admin resolution.

PIN-based member check-in.

### Request

```json
{
  "pin": "1234",
  "sessionId": "s1"
}
```

### Success Response

```json
{
  "data": {
    "memberName": "Ivan Horvat",
    "sessionTitle": "No-Gi Fundamentals",
    "checkedInAt": "2026-05-01T17:55:00Z"
  }
}
```

### Possible Errors

* INVALID_PIN
* MEMBERSHIP_EXPIRED
* MEMBERSHIP_PAUSED
* DUPLICATE_CHECKIN
* SESSION_CLOSED
* MEMBER_SUSPENDED

---

## POST /attendance/manual

Manual attendance add by admin.

---

## POST /attendance/{id}/void

Void an attendance record without deleting historical data.

### Request

```json
{
  "reason": "Duplicate accidental entry"
}
```

Rules:

* Authorized admin only
* Original record remains preserved in system history
* Use when attendance was created in error.

---

## GET /members/{id}/attendance

Attendance history for member.

---

## GET /sessions/{id}/attendance

Attendance list for session.

---

# 7. Dashboard

## GET /dashboard/summary

Return key KPI data.

### Example Response

```json
{
  "data": {
    "activeMembers": 120,
    "expiringSoon": 8,
    "todayAttendance": 34
  }
}
```

---

# 8. Reports

## GET /reports/attendance

Attendance report by date range.

### Query Example

```txt
?from=2026-05-01&to=2026-05-31
```

## GET /reports/attendance/export

Export attendance report as CSV.

---

## GET /reports/memberships/expiring

List memberships expiring soon.

## GET /reports/memberships/expiring/export

Export expiring memberships report as CSV.

---

## GET /reports/members/active

List active members.

## GET /reports/members/export

Export active members report as CSV.

---

# Authorization Matrix (MVP)

## Admin

Can access all endpoints.

MVP note:

* No separate staff role is included in MVP.

---

# Validation Rules

Examples:

* Required fields return VALIDATION_ERROR
* Invalid IDs return NOT_FOUND
* Unauthorized returns 401
* Forbidden returns 403
* Duplicate conflicts return 409 where appropriate

---

# Security Rules

* Never return password hashes
* Never return PIN hashes
* Rate limit login and check-in endpoints if needed
* Validate all input
* Enforce authorization on backend
* Log sensitive administrative actions

---

# Versioning Strategy

Start with `/api` during the current foundation phase.

If breaking changes are introduced later:

* introduce `/api/v1`
* add newer versions only when needed
* maintain a migration path where practical

---

# Open Decisions

* None at current MVP planning level.

---

# Done Criteria

This spec is ready for implementation when:

* Core resources are defined
* Endpoint naming is consistent
* Auth model is clear enough to build
* Error format is agreed
* Main workflows are represented
* Role protection expectations are clear
* Open decisions are tracked
