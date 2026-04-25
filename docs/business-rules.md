# business-rules.md

## Purpose

Define the business rules that the Jiu Jitsu academy membership system must enforce.

These rules guide backend implementation, frontend behavior, validation, testing, and operational decisions.

---

## Core Principles

* Rules must be enforced by the backend.
* Frontend may guide users but is not the source of truth.
* Rules should be explicit, testable, and consistent.
* Important actions should be auditable over time, but full audit coverage may be phased.
* Prefer predictable behavior over hidden logic.

---

## User Roles

## Admin

Can:

* Manage members
* Manage memberships and plans
* Manage sessions
* View all reports
* Correct attendance
* Reset member PINs
* Configure system settings (future)

## Staff (Post-MVP)

Out of MVP for now.

## Member (Future)

Out of MVP unless explicitly enabled later.

---

## Member Rules

* Every member must have a unique identifier.
* Required MVP fields are first name, last name, PIN, and member status.
* Optional MVP fields are email, phone, date of birth, and internal notes.
* A member may exist without an active membership.
* Inactive members should be visually distinguishable.
* Soft delete is preferred over hard delete for historical data.
* Duplicate member creation should be prevented where practical.
* Internal notes are admin-only and must not be exposed to unauthorized clients.
* Email must be unique when provided.
* Phone should be unique when provided.
* The system should warn about possible duplicates based on matching names, contact data, or date of birth.
* The system must not auto-merge members in MVP.

### Member Statuses

Recommended MVP operational statuses:

* Active
* ExpiringSoon
* Expired
* Paused
* Suspended
* Inactive

Rules:

* Active means the member can attend sessions now.
* ExpiringSoon means the membership is still active but expires within 7 days.
* Expired means the valid membership period has ended.
* Paused means the membership is temporarily frozen and cannot check in.
* Suspended means the member is manually blocked by admin.
* Inactive means the profile exists but the member is not currently participating.
* Paused and Suspended are stored states.
* Active, ExpiringSoon, and Expired should be derived from membership dates and state.
* Status changes may require audit logging.

---

## Membership Plan Rules

Membership plans define reusable offerings.

Examples:

* Monthly Unlimited
* 2x Per Week
* Kids Program
* Drop-In

Rules:

* Plans may be active or inactive.
* Inactive plans cannot be newly assigned unless explicitly allowed.
* Historical memberships keep the original plan details where needed.
* Price can change in future without corrupting history.

---

## Membership Rules

A membership represents a member's enrollment in a plan for a time period.

### Membership Statuses

* Pending (optional)
* Active
* Paused
* Expired
* Cancelled

### Core Rules

* A membership has a start date.
* A membership may have an end date.
* Status may be derived from dates and flags.
* Only valid memberships allow check-in.
* Historical memberships must remain viewable.

### Renewal Rules

* If membership is active and not expired, renewal extends the current membership end date.
* If membership is expired, renewal creates a new membership period starting on the renewal date.
* If no membership exists, renewal creates a new membership period.
* Renewal behavior must be consistent across the system.
* Renewal action should be auditable.

### Pause Rules

* Paused memberships cannot check in.
* Minimum pause duration is 7 days.
* Maximum single pause duration is 30 days.
* Maximum total paused days per membership is 60 days.
* Pause must start today or in the future.
* Pauses cannot be backdated in MVP.
* Only active memberships can be paused.
* Pause freezes remaining time and extends the membership end date by the paused duration.
* Pause start and end should be recorded.
* Admin may resume a pause early.
* Re-activation should preserve rules consistently.

### Cancellation Rules

* Cancelled memberships cannot check in.
* Cancellation does not remove historical attendance.
* Refund logic is out of MVP unless added later.

### Expiry Rules

* Membership becomes expired when valid period ends.
* Expired memberships cannot check in.
* Expiring soon logic should support dashboard alerts.

---

## PIN Rules

PIN is used for fast member check-in.

### Format

Recommended MVP:

* Numeric only
* 4 digits

### Security Rules

* PIN must be stored hashed, never plain text.
* PIN should never be returned in API responses.
* PIN reset must be authorized.
* Admin can reset PIN.
* PIN must be unique among active members so check-in can identify one member safely.

### Verification Rules

* Backend verifies PIN.
* Failed attempts may be rate-limited.
* Repeated failures may be logged.
* Error messages should not reveal sensitive details.

Example safe message:

* Check-in failed.

---

## Session / Class Rules

A session represents a training class or event.

Examples:

* Morning Class
* No-Gi Fundamentals
* Kids Class
* Open Mat

### Required Data

Typically:

* Title
* Date
* Start time
* End time
* Capacity (optional)
* Instructor (optional)

### Rules

* Session times must be valid.
* End time must be after start time.
* Past sessions may be read-only depending on policy.
* Cancelled sessions should be clearly marked.

### Capacity Rules (MVP)

* Session capacity is part of MVP and can be edited by admin.
* Check-in should be blocked when session is full.
* Session cannot exceed capacity unless an explicit admin override policy is introduced later.

---

## Check-In Rules

This is a critical workflow.

### Standard Flow

To check in, the system must verify:

1. Member exists
2. PIN is valid
3. Session exists and is open if required
4. Member is allowed to attend
5. Membership is active
6. Duplicate attendance does not already exist

### Success Result

* Attendance record created
* Success feedback shown

### Failure Examples

* Invalid PIN
* Membership expired
* Membership paused
* Duplicate check-in
* Session closed
* Suspended member

### Duplicate Prevention

Default rule:

* One member can check in once per session.

Implementation recommendation:

* Enforce in code and database constraint where possible.

### Manual Override

Admin may manually add attendance if policy allows.
Full audit trail for attendance overrides is not required in MVP.

---

## Attendance Rules

Attendance records are historical facts and should be protected.

### Core Rules

* Attendance belongs to one member.
* Attendance belongs to one session.
* Attendance has timestamp.
* Source may be stored (PIN, admin manual, import).

### Corrections

Allowed actions may include:

* Remove accidental attendance
* Add missed attendance
* Change source or note

Rules:

* Corrections should record who made the change.
* Original timestamp/history should be preserved where practical.
* Silent destructive edits should be avoided.
* In MVP, attendance corrections should use soft delete / void behavior with `updatedAt` and `updatedBy`.

---

## Reporting Rules

Reports depend on consistent data rules.

### Time Rules

* Store timestamps in UTC.
* Use the configured academy local timezone for display/report grouping.
* Date range boundaries must be clearly defined.

Timezone decision:

* The academy timezone must be explicitly configured before implementation.
* Do not assume a specific timezone until the real academy timezone is confirmed.

### Metrics Examples

* Attendance count by day/week/month
* Active memberships
* Expiring memberships
* Most active members
* Session attendance totals

---

## Search And Filtering Rules

Member search should support:

* Name
* Status
* Active membership state
* Expiry soon

Rules:

* Results should be paginated when data grows.
* Filters should be consistent across UI and API.

---

## Audit Rules

The following actions should ideally create audit entries:

* Login failures (carefully)
* Member creation/edit
* Membership assignment
* Renewal
* Pause/cancel/reactivate
* PIN reset
* Role changes

Post-MVP:

* Attendance correction

Attendance correction audit entries are explicitly out of MVP.
Post-MVP attendance corrections must create immutable audit records with before/after values, actor, timestamp, and reason.

Audit entries should include:

* Action type
* Actor
* Timestamp
* Target record
* Relevant summary data

---

## Data Protection Rules

Sensitive data must not be exposed unnecessarily.

Never expose:

* Password hashes
* PIN hashes
* Secrets
* Internal tokens

Limit access to personal data based on role.

---

## Operational Rules

* System should remain usable during busy check-in times.
* Common tasks should require minimal clicks.
* Error states should be clear to admin.
* Historical data should not disappear unexpectedly.

---

## Conflict Resolution Rules

If rules conflict:

1. Security rules win.
2. Data integrity rules win over convenience.
3. Explicit documented rule wins over assumption.
4. If unclear, escalate decision and document outcome.

---

## Open Decisions To Finalize

* None at current MVP planning level.

---

## Done Criteria

This document is complete enough for implementation when:

* Membership lifecycle rules are clear
* Check-in rules are clear
* Attendance rules are clear
* Role permissions are clear enough to build MVP
* Security-sensitive rules are defined
* Reporting time rules are defined
* Open decisions are tracked explicitly
