# AGENTS.md

## Project Overview

This project is a membership management system for a Jiu Jitsu academy.

Main goals:

* Manage members
* Track memberships
* Member PIN check-in for trainings
* Attendance tracking
* Admin dashboard
* Reporting and insights
* Reliable, secure, scalable system

Primary users:

* Admin
* Members

MVP note:

* Internal access is admin-only for MVP.
* Staff can be introduced in a later phase if needed.

## Project Structure

```txt
/frontend
/backend
/testing
/docs
```

Each folder contains its own `AGENTS.md` with local rules.

If local rules conflict with root rules:

* Local rules win for that folder only.
* Root rules still apply everywhere else.

## Core Engineering Principles

### Design Principles

* SOLID where practical
* DRY
* KISS
* YAGNI
* Prefer composition over inheritance
* Separation of concerns
* Single responsibility

### Code Quality

* Readability first
* Clear naming
* Small focused functions/classes
* Avoid unnecessary complexity
* Refactor when needed
* Leave code cleaner than you found it

### Maintainability

* Predictable structure
* Easy for new developers to understand
* Avoid hidden side effects
* Prefer explicit behavior over magic

### Scalability

* Design for future growth
* Support larger user/data volumes
* Avoid short-term hacks

## Architecture Rules

* Clear frontend/backend separation
* Use API contracts / DTOs
* Centralize shared types when useful
* Business logic in backend
* UI logic in frontend
* Tests validate real behavior

## Security Rules

* Validate all external input
* Never trust client-side data alone
* Protect admin functionality
* Use auth/authz properly
* No secrets in code
* Use environment variables
* Log important failures

## Performance Rules

* Efficient queries
* Avoid unnecessary renders
* Pagination/filter/search for large lists
* Prevent N+1 queries
* Optimize expensive operations

## Usability Rules

* Build for real gym usage
* Fast common workflows
* Minimal clicks/taps
* Clear labels and feedback
* Mobile-friendly where needed
* Reliable during busy check-ins

## Accessibility Rules

* Keyboard navigation
* Semantic HTML
* Inputs have labels
* Good contrast
* Do not rely only on color

## Testing Rules

No feature is complete without appropriate testing.

Minimum expectations:

* Unit tests for core logic
* Integration tests for APIs/services
* End-to-end tests for key flows
* Regression coverage for bug fixes


## Documentation Rules

Update docs when changing:

* Setup steps
* Architecture
* API contracts
* Environment variables
* Major workflows

Use `/docs`.

## Git Workflow

* Small focused commits
* Clear commit messages
* One concern per PR when possible
* Do not mix unrelated changes

Examples:

* feat: add member check-in flow
* fix: prevent duplicate attendance records
* refactor: simplify membership service
* test: add attendance API coverage

## Done Criteria

A task is done only when:

### For Planning / Documentation Tasks

* Scope, decisions, or requirements are clearly documented
* Outputs are placed in the correct project location
* Documents are internally consistent and aligned with related docs
* Open questions, assumptions, and risks are explicitly tracked
* Guidance is actionable enough for implementation to begin

### For Implementation Tasks

* Feature works
* Code follows standards
* Tests pass
* No lint/type errors
* No obvious security issues
* Documentation updated if needed
* Code is maintainable

## Agent Behavior

Agents should:

* Understand existing code before changing it
* Reuse existing patterns
* Avoid unnecessary rewrites
* Ask when requirements are unclear
* Explain tradeoffs when relevant
* Prefer robust long-term solutions
