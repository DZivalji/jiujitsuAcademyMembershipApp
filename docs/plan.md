# plan.md

## Purpose

This document defines the project plan for the Jiu Jitsu academy membership system.

Phase 1 is planning only.

Phase 1 does not include building production features.
Its goal is to remove ambiguity, choose the right foundations, and prepare the project for clean implementation in later phases.

---

## Planning Principles

* Plan before building
* Prefer clear decisions over premature coding
* Reduce technical and product risk early
* Keep scope realistic for a first usable release
* Define acceptance criteria before implementation
* Document important decisions so future work stays consistent

---

## Product Vision

Build a reliable membership management system for a Jiu Jitsu academy that supports:

* member management
* membership tracking
* PIN-based member check-in
* attendance tracking
* admin workflows
* reporting and operational insights

Primary users:

* admin
* members

---

## Phase 1 - Planning And Foundation Definition

### Phase 1 Goal

Produce the decisions, documentation, and delivery structure required to begin implementation with confidence.

### Phase 1 Expected Outputs

By the end of Phase 1, the project should have:

* agreed scope for MVP and post-MVP
* defined user roles and main workflows
* chosen technical stack with rationale
* proposed system architecture
* initial domain model
* draft API contract direction
* security and authentication approach
* testing strategy
* delivery roadmap for implementation phases
* identified risks, assumptions, and open questions

---

### 1. Scope Definition

Define exactly what the first release must do.

Deliverables:

* MVP feature list
* out-of-scope list
* priority ranking for features
* release assumptions

Confirmed scope decisions:

* Mandatory first release workflows are admin auth, member management, memberships, sessions, public PIN check-in, dashboard, basic reports, and CSV export.
* Later phases include member self-service, payments, messaging, bulk import, advanced analytics, mobile features, and multi-role internal permissions.
* Basic reports and CSV exports are part of MVP.
* Member self-service is post-MVP; internal access is admin-only in MVP.

Output:

* documented MVP scope with clear boundaries

Resolved scope decisions:

* MVP internal access is admin-only
* Members use the public PIN check-in flow only
* First release focuses on daily gym operations, not platform breadth

---

### 2. User Roles And Core Workflows

Define who uses the system and what they need to do.

Core roles:

* admin
* member

Core workflows to define:

* create and manage members
* assign, renew, pause, or cancel memberships
* member PIN check-in
* attendance recording and correction
* session/class management
* dashboard review
* reporting and exports

Confirmed workflow and role decisions:

* Admin-only actions include internal management of members, memberships, sessions, attendance corrections, dashboard access, and reports.
* No non-admin internal roles are needed in MVP.
* Members have no authenticated portal access in MVP and use only the public PIN check-in flow.
* Failed check-in returns a safe error message and must not create attendance.

Output:

* role matrix
* workflow summaries for key user journeys

Mandatory MVP workflows:

* admin login and protected admin access
* member CRUD and search/filter
* membership creation, renewal, pause, resume, and history
* session creation, editing, scheduling, and capacity setup
* public PIN check-in with duplicate and capacity protection
* dashboard summary and alerts
* reports and CSV export

---

### 3. Business Rules Definition

Document the rules that implementation must enforce.

Rules to define:

* membership statuses and transitions
* attendance rules
* duplicate check-in prevention
* PIN format, reset flow, and failure handling
* active vs inactive member behavior
* session capacity rules
* reporting date and timezone rules

Confirmed business-rule decisions:

* A member can check in only once per session.
* Inactive members cannot check in.
* When a membership validity period ends, it becomes expired and check-in is blocked.
* Attendance correction audit trail is post-MVP unless priorities change.

Resolved MVP decisions:

* PIN must be unique and 4 digits
* Renewal extends active memberships and creates a new period when expired
* Session capacity is included in MVP and can be edited by admin

Output:

* business rules reference for backend and frontend teams

---

### 4. Technical Stack Decisions

Choose the stack before implementation starts.

Decision areas:

* frontend framework and app structure
* backend framework and architecture style
* database engine
* authentication approach
* hosting/deployment direction
* testing tools
* CI/CD approach

Technical decisions already made:

* PostgreSQL is the database for MVP
* JWT is the authentication approach for MVP

Remaining technical decisions to finalize:

* None at Phase 1 planning level.

Implementation note:

* Frontend structure is defined in `frontend/agents.md`
* Backend project layout is defined in `backend/agents.md`
* Docker will be introduced in Phase 2 as part of project setup

Output:

* documented stack decisions with short rationale

---

### 5. Architecture Definition

Define the high-level system design.

Topics to cover:

* frontend/backend responsibilities
* API boundary and contract ownership
* domain/application/infrastructure separation
* shared types strategy
* validation boundaries
* error handling approach
* logging and observability baseline

Output:

* architecture overview
* component responsibility summary

---

### 6. Domain Model Planning

Define the main entities before writing code.

Expected domain entities:

* member
* membership
* membership plan
* attendance record
* training session
* user/admin account
* role/permission

Confirmed domain-model planning points:

* Required entity fields are defined by the MVP member, membership, session, and attendance rules.
* Main entity relationships are documented between member, membership, membership plan, session, attendance, and admin account records.
* Sensitive fields include passwords, PINs, hashes, secrets, internal tokens, and protected internal notes.
* Records requiring audit coverage are identified in the business rules and security planning docs.

Output:

* initial entity list
* relationship outline
* draft data model notes

---

### 7. API Planning

Define API direction before endpoint implementation.

Topics to define:

* API style and versioning
* request/response conventions
* error response shape
* pagination, filtering, and sorting conventions
* authentication and authorization rules
* DTO naming conventions
* UTC date handling and serialization rules

Resolved MVP decisions:

* Access token lifetime is 15 minutes
* Refresh token lifetime is 7 days
* Refresh token is stored in a secure HttpOnly cookie
* CSV export is included in MVP
* Bulk import is deferred until post-MVP

Likely API areas:

* auth
* members
* memberships
* sessions
* attendance
* dashboard
* reports

Output:

* draft API contract outline

---

### 8. Security And Compliance Planning

Define the baseline security model early.

Topics to define:

* password hashing standard
* PIN storage and verification approach
* admin authorization model
* audit logging requirements
* rate limiting or lockout rules
* sensitive data handling
* environment variable policy

Confirmed security-planning decisions:

* Member PINs must be stored hashed.
* Audit-relevant actions include login failures, member changes, membership changes, PIN resets, and role changes.
* Password hashes, PIN hashes, secrets, internal tokens, and unauthorized internal notes must never be exposed to the frontend.

Output:

* security baseline for implementation phases

---

### 9. Testing Strategy

Define how quality will be verified once implementation starts.

Testing areas:

* backend unit tests
* backend integration tests
* frontend unit/component tests
* end-to-end tests for critical workflows
* regression tests for bugs

Implementation note:

* formal frontend test setup is introduced in Phase 2 Step 9, but coverage should begin as soon as real auth and data-driven screens appear in Step 7 and later phases

Critical workflows to prioritize later:

* admin login
* member creation
* membership assignment and renewal
* member check-in via PIN
* duplicate attendance prevention
* role-protected admin access

Output:

* documented testing strategy by layer

---

### 10. Delivery Plan For Implementation Phases

Break implementation into realistic phases after planning is approved.

Phase structure:

* Phase 2: project setup and technical foundation
* Phase 3: member and membership core
* Phase 4: sessions and check-in
* Phase 5: dashboard and reporting
* Phase 6: quality hardening and release readiness

Output:

* implementation roadmap with sequencing and dependencies

---

### 11. Risks, Assumptions, And Open Questions

Track what is still uncertain before implementation starts.

Expected risks:

* unclear membership business rules
* weak PIN security design
* API/frontend contract drift
* over-scoped MVP
* reporting requirements changing late
* inconsistent timezone handling

Confirmed planning assumptions:

* admin-only internal access is enough for MVP
* admin dashboard is needed early
* attendance accuracy is a core business requirement
* the system should support future growth without major redesign

Output:

* maintained list of risks, assumptions, and unresolved decisions

---

## Phase 1 Done Criteria

Phase 1 is complete when:

* MVP scope is documented and agreed
* key roles and workflows are defined
* major business rules are written down
* technical stack choices are decided
* architecture direction is documented
* main entities and relationships are identified
* API conventions are defined at a draft level
* security baseline is documented
* testing strategy is documented
* implementation phases are sequenced
* major risks and open questions are tracked

Phase 1 is not complete just because folders, apps, or services exist.
It is complete when implementation can begin with clear direction and fewer unknowns.

---

## Phase 2 - Project Setup And Technical Foundation

Implementation begins here.

Detailed execution plan:

* See `docs/phase-2-plan.md`

Goals:

* initialize frontend and backend projects
* establish code structure and shared conventions
* setup database, environments, and developer tooling
* introduce Docker-based local development setup
* create CI baseline
* prepare auth foundation

Expected outputs:

* runnable frontend and backend foundations
* database connectivity and migration setup
* initial auth scaffolding
* linting, formatting, and test tooling
* shared frontend API, form, and error-handling foundations

Frontend sequencing note:

* keep frontend auth/session handling lightweight during shared plumbing work
* finalize frontend session behavior when backend auth becomes real in Phase 2 Step 7
* introduce the standard frontend server-state/query pattern when authenticated or data-driven screens become real in Step 7 or at the start of Phase 3

---

## Phase 3 - Members And Membership Core

Goals:

* implement member management
* implement membership plans and assignments
* support search, filtering, and status tracking

Expected outputs:

* member CRUD flows
* membership state management
* member profile foundation

Frontend implementation note:

* if a shared query/server-state library was not finalized during Phase 2 Step 7, Phase 3 should begin by standardizing it before member and membership screens expand

---

## Phase 4 - Sessions And Check-In

Goals:

* implement training sessions/classes
* implement PIN-based member check-in
* record and validate attendance

Expected outputs:

* session management
* check-in flow
* duplicate prevention and failure handling

---

## Phase 5 - Dashboard And Reporting

Goals:

* provide operational visibility for admin users
* surface attendance and membership insights

Expected outputs:

* dashboard KPIs
* attendance summaries
* expiring membership visibility
* initial reporting capability

---

## Phase 6 - Quality Hardening And Release Readiness

Goals:

* strengthen quality, reliability, and usability
* prepare for deployment and ongoing support

Expected outputs:

* stronger automated test coverage
* performance and UX improvements
* deployment readiness
* production checklist

---

## Ongoing Standards

* keep scope controlled
* keep architecture decisions documented
* keep features small and testable
* update docs when plans or architecture change
* refactor duplication before it becomes structural debt
* protect security-sensitive flows from shortcuts
