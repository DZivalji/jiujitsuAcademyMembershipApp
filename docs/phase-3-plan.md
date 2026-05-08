# phase-3-plan.md

## Purpose

Define the step-by-step implementation plan for Phase 3 of the Jiu Jitsu academy membership system.

Phase 3 is the first core business-feature phase.
Its goal is to deliver usable admin workflows for members and memberships on top of the Phase 2 technical foundation.

This document expands the high-level Phase 3 note in `docs/plan.md` and the close-out guidance in `docs/phase-3-handoff.md`.

---

## Phase 3 Summary

Phase 3 focuses on member management and membership lifecycle foundations.

By the end of Phase 3, the team should have:

* member CRUD flows with search, filter, pagination, and status visibility
* membership plan management needed for MVP assignment flows
* member-to-membership assignment and history tracking
* membership renewal, pause, resume, and cancellation workflows
* backend and frontend test coverage for the first real business slice
* documentation accurate enough to begin Phase 4 without reinterpreting member or membership behavior

Phase 3 does not complete sessions, PIN check-in, dashboard metrics, or reports.
It prepares those later features by making member and membership data trustworthy and operational.

---

## Phase 3 Objectives

* deliver the first real admin workflows against production-style API contracts
* standardize feature implementation patterns for future business modules
* enforce member and membership business rules in backend code and database constraints
* provide a clean admin UX for common daily tasks
* expand automated coverage around business rules before feature volume grows

---

## Scope

### In Scope

* member list, detail, create, update, status-change, and PIN reset flows
* member search, filtering, pagination, and duplicate warning behavior
* membership plan list, create, update, activate, and deactivate flows
* membership assignment to members
* membership history visibility
* membership renewal, pause, resume, and cancellation workflows
* frontend server-state standardization for real data-driven admin screens
* business-rule coverage for member and membership behavior

### Out Of Scope

* training session management
* public PIN check-in flow
* attendance correction workflows
* dashboard KPI integration
* expiring-membership reports and CSV exports
* forgot-password, MFA, and broader auth hardening deferred from Phase 2
* member self-service and non-admin internal roles

---

## Entry Criteria

Phase 3 should begin only after the Phase 2 foundation remains the working baseline:

* `docs/phase-3-handoff.md`
* `docs/api-spec.md`
* `docs/business-rules.md`
* `docs/architecture.md`
* `docs/testing.md`
* `docs/environment.md`

Practical start assumptions:

* backend auth and protected admin access are working
* frontend login and protected admin shell are working
* PostgreSQL migrations and local startup paths are documented
* starter domain entities from Phase 2 are present and can be extended without redesign

---

## Workstreams

Phase 3 should be executed through the following workstreams:

1. contract and workflow alignment
2. member management backend
3. member management frontend
4. membership plan and assignment backend/frontend
5. membership lifecycle workflows
6. testing, documentation, and handoff

---

## Step-By-Step Plan

## Step 1. Lock the Phase 3 implementation contract

Goal:
Start Phase 3 with one shared interpretation of member and membership behavior.

Tasks:

* confirm the exact first-slice endpoint order from `docs/phase-3-handoff.md`
* standardize pagination, search, filter, and sort rules for `GET /members`
* define how duplicate warnings are returned without blocking valid creates/updates
* confirm member detail payload shape for current membership summary and recent attendance summary
* confirm the member-status model: stored states vs derived membership-driven states
* adopt TanStack Query as the standard frontend server-state layer before the first real data-driven admin screens expand
* record any contract clarifications back into `docs/api-spec.md` only if the implementation requires them

Outputs:

* stable implementation slice order
* agreed request/response expectations for the first member and membership flows
* decision to use TanStack Query for Phase 3 frontend data access

Dependencies:

* Phase 2 complete

Acceptance criteria:

* backend and frontend can implement the same endpoints without guessing payload shape
* the team knows whether status values are derived, stored, or both in each workflow
* the frontend data-fetching approach is fixed before member screens grow

---

## Step 2. Implement backend member read and write foundations

Goal:
Deliver the first production-style backend feature slice under `Application/Members/`.

Tasks:

* add feature folders for `Application/Members/Commands`, `Queries`, `DTOs`, and `Validators`
* implement `GET /api/members`
* implement `POST /api/members`
* implement `GET /api/members/{id}`
* implement `PUT /api/members/{id}`
* add request validation for required fields, email format, phone format where applicable, and PIN rules
* enforce duplicate protection for email, phone, and active-member PIN rules
* add efficient filtering and pagination queries
* return DTOs only and keep entity logic out of controllers
* add indexes or schema adjustments if Phase 2 baseline constraints are not yet sufficient

Outputs:

* working member API read and write baseline
* backend validation and duplicate handling for core member data
* reusable member application structure for later endpoints

Dependencies:

* Step 1

Acceptance criteria:

* admins can create, list, view, and update members through protected endpoints
* list queries support pagination and agreed filters without N+1 behavior
* PIN and sensitive internal data are not returned in API responses

---

## Step 3. Build the frontend member management foundation

Goal:
Expose the member API through a usable admin workflow.

Tasks:

* add TanStack Query provider and shared query conventions if not already present
* add typed member API client code under `frontend/src/lib/api`
* build the admin members index route bound to the real API
* support search, filter, pagination, loading, error, and empty states
* build the member create flow with React Hook Form and Zod validation
* build the member edit flow
* add a member detail shell that can host membership history and recent attendance later in the phase
* map backend validation and conflict errors to clear admin-facing messages

Outputs:

* usable admin members screen
* consistent frontend server-state pattern for later admin features
* member create and edit UX ready for real operations

Dependencies:

* Step 1
* Step 2

Acceptance criteria:

* admin can create and edit members from the UI
* the member list remains understandable in loading, empty, and failure cases
* no raw fetch logic is scattered through route components

---

## Step 4. Add member status and PIN administration

Goal:
Complete the minimum member-management workflows needed for daily operations.

Tasks:

* implement `PATCH /api/members/{id}/status`
* implement `POST /api/members/{id}/reset-pin`
* define allowed and disallowed manual status transitions
* ensure PIN reset always re-hashes the value and never exposes it afterward
* add admin UI actions for status changes and PIN reset
* clearly distinguish member suspension/inactivation from membership-derived statuses in the UI

Outputs:

* member lifecycle admin actions beyond basic profile editing
* secure PIN reset workflow ready for future check-in use

Dependencies:

* Step 2
* Step 3

Acceptance criteria:

* admins can change allowed member statuses intentionally
* PIN reset is authorized, validated, and audited/logged appropriately
* UI does not confuse manual member state with membership-driven status

---

## Step 5. Implement membership plan management

Goal:
Provide the reusable catalog required for assigning memberships cleanly.

Tasks:

* implement `GET /api/membership-plans`
* implement `POST /api/membership-plans`
* implement `PUT /api/membership-plans/{id}`
* implement `PATCH /api/membership-plans/{id}/status`
* support plan fields needed for MVP assignment flows
* preserve historical integrity when plans change over time
* build admin list/create/edit/status UI for plans

Outputs:

* manageable membership plan catalog
* frontend and backend structure ready for later pricing/reporting additions

Dependencies:

* Step 1

Acceptance criteria:

* admins can manage active and inactive plans
* inactive plans cannot be newly assigned unless a documented exception is added later
* historical memberships remain interpretable even if plan details change

---

## Step 6. Implement membership assignment and history

Goal:
Connect members to plans and make their membership timeline visible.

Tasks:

* implement `POST /api/members/{id}/memberships`
* implement `GET /api/members/{id}/memberships`
* expose the current membership summary in `GET /api/members/{id}`
* validate assignment inputs, dates, and plan eligibility
* build the member-profile membership assignment form
* build membership history presentation on the member detail screen

Outputs:

* member-to-membership assignment workflow
* visible membership history for operational use

Dependencies:

* Step 2
* Step 3
* Step 5

Acceptance criteria:

* admin can assign a plan to a member from the UI
* current membership and history are visible without leaving the member context
* invalid plan or date combinations are blocked consistently

---

## Step 7. Implement membership lifecycle workflows

Goal:
Enforce the core business rules that later check-in and reporting features depend on.

Tasks:

* implement `POST /api/memberships/{membershipId}/renew`
* implement `POST /api/memberships/{membershipId}/pause`
* implement `POST /api/memberships/{membershipId}/resume`
* implement `POST /api/memberships/{membershipId}/cancel`
* enforce renewal, pause, resume, cancellation, and expiry rules from `docs/business-rules.md`
* ensure pause duration and total paused-day limits are validated
* recalculate end dates and remaining time consistently
* build frontend actions, confirmations, and result feedback for each lifecycle action

Outputs:

* working membership lifecycle management
* business-rule implementation that Phase 4 check-in can trust

Dependencies:

* Step 5
* Step 6

Acceptance criteria:

* renewals behave correctly for active and expired memberships
* pauses and resumes follow minimum, maximum, and backdate rules
* cancelled or paused memberships are represented clearly for later check-in enforcement

---

## Step 8. Add Phase 3 automated coverage

Goal:
Protect the first business slice before later phases stack on top of it.

Tasks:

* add backend unit tests for member validation, duplicate handling, status behavior, and membership lifecycle rules
* add backend integration tests for member endpoints, membership plan endpoints, assignment, and lifecycle flows
* add frontend unit/component tests for member forms, tables, and error handling
* expand Playwright coverage to include at least member create/edit and membership assignment happy paths
* add regression tests for any bug fixes found during implementation

Outputs:

* business-rule test baseline for members and memberships
* end-to-end confidence in the first real admin workflows

Dependencies:

* Steps 2 through 7

Acceptance criteria:

* critical Phase 3 workflows have automated coverage
* test commands remain documented and runnable
* the team can extend the suite in Phase 4 without restructuring it first

---

## Step 9. Finish documentation and Phase 4 handoff input

Goal:
Close Phase 3 with clear guidance for session and check-in implementation.

Tasks:

* update `README.md` if setup or phase references change
* update `docs/api-spec.md` if final endpoint behavior differs from the current draft
* record any member or membership business-rule clarifications in `docs/business-rules.md`
* document known deferred items that Phase 4 must account for
* note any technical debt introduced during Phase 3 and how to address it
* prepare a short Phase 4 handoff note focused on session and check-in dependencies

Outputs:

* accurate Phase 3 documentation
* clearer Phase 4 starting point

Dependencies:

* all previous steps

Acceptance criteria:

* a teammate can start session and check-in work without rediscovering member or membership behavior
* deferred work is visible and intentional

---

## Recommended Sequence By Track

### Backend

1. Step 1
2. Step 2
3. Step 4 backend scope
4. Step 5 backend scope
5. Step 6 backend scope
6. Step 7 backend scope
7. Step 8 backend scope

### Frontend

1. Step 1
2. Step 3
3. Step 4 frontend scope
4. Step 5 frontend scope
5. Step 6 frontend scope
6. Step 7 frontend scope
7. Step 8 frontend scope

### Shared

1. Step 8
2. Step 9

---

## Suggested Task Breakdown

Use the following tasks as the initial execution board for Phase 3:

* `P3-01` standardize member list query contract, filters, and duplicate-warning response shape
* `P3-02` add TanStack Query and shared server-state conventions in the frontend
* `P3-03` implement backend member list endpoint with pagination and filtering
* `P3-04` implement backend member create endpoint with PIN hashing and duplicate validation
* `P3-05` implement backend member detail and update endpoints
* `P3-06` build frontend admin member list screen against the real API
* `P3-07` build frontend member create and edit flows
* `P3-08` implement backend member status-change and PIN reset endpoints
* `P3-09` build frontend member status and PIN reset actions
* `P3-10` implement backend membership plan CRUD and status endpoints
* `P3-11` build frontend membership plan list and maintenance screens
* `P3-12` implement backend member membership assignment and history endpoints
* `P3-13` build frontend member-profile membership assignment and history UI
* `P3-14` implement backend membership renew, pause, resume, and cancel endpoints
* `P3-15` build frontend membership lifecycle actions and confirmations
* `P3-16` add backend unit and integration tests for Phase 3 workflows
* `P3-17` add frontend component coverage for Phase 3 screens and forms
* `P3-18` expand Playwright coverage for member and membership happy paths
* `P3-19` update docs and prepare Phase 4 dependency notes

---

## Suggested Milestones

### Milestone A - Members Usable

Includes:

* Steps 1 through 4

Result:

* admins can manage members end to end with real API-backed screens

### Milestone B - Membership Core Usable

Includes:

* Steps 5 through 7

Result:

* admins can manage plans, assign memberships, and run lifecycle actions

### Milestone C - Phase Ready For Expansion

Includes:

* Steps 8 and 9

Result:

* tests and docs are strong enough to begin sessions and check-in work

---

## Risks And Watchouts

* unclear status semantics can create drift between member status and membership status
* delaying server-state standardization too long will fragment frontend data-fetching patterns
* weak duplicate handling can create PIN conflicts that later break check-in
* lifecycle date logic can become inconsistent if renew, pause, resume, and cancel are implemented separately without shared rules
* skipping automated coverage here will make Phase 4 check-in bugs harder to isolate

---

## Open Questions

At the current planning level, no new Phase 3-specific blocking questions are required.

Implementation-time decisions that should be documented when finalized:

* exact duplicate-warning response format for member create and update flows
* whether member status patches can set only stored states or also trigger derived status recalculation
* whether membership plan price snapshots are stored directly on membership records in Phase 3 or deferred until reports need them
* whether membership history in the member detail screen includes attendance summary immediately or remains a later enhancement

---

## Phase 3 Done Criteria

Phase 3 is complete when:

* member CRUD and search/filter flows work end to end
* member status-change and PIN reset workflows work securely
* membership plan management works
* membership assignment and history work
* renewal, pause, resume, and cancellation flows enforce documented rules
* backend, frontend, and E2E coverage exist for critical Phase 3 workflows
* documentation reflects actual endpoint behavior and operational assumptions
* the repository is ready for Phase 4 session and check-in delivery

Phase 3 is not complete just because members can be created.
It is complete when member and membership data are reliable enough to power sessions, check-in, dashboard metrics, and reporting without reworking the foundations.
