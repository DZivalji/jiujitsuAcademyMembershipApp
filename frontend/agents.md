# Frontend AGENTS.md

## Purpose

This document defines how developers and coding agents should build, maintain, and improve the frontend application for the Jiu Jitsu academy membership system.

The frontend must be fast, reliable, maintainable, testable, and pleasant to use in real gym operations.

## Product Goals

The frontend supports two primary user groups:

### Admin Users

* Manage members
* View membership status
* Track attendance
* Manage training sessions
* Search and filter records
* Use dashboards and reports

### Members

* Enter PIN
* Select training session
* Check in quickly
* Receive clear confirmation/error feedback

## Core Frontend Principles

### Build for Real Use

* Optimize for speed during busy class times.
* Common tasks should require minimal clicks.
* Interfaces should be obvious without training.
* Prevent avoidable mistakes.
* Prefer clarity over cleverness.

### Code Quality

* Readable code is more important than clever code.
* Use clear names for components, props, variables, hooks, and functions.
* Keep files focused and reasonably small.
* Avoid dead code and commented-out legacy code.
* Refactor when complexity grows.

### Maintainability

* New developers should understand any feature quickly.
* Follow consistent patterns.
* Avoid duplicate logic.
* Keep dependencies intentional.
* Favor explicit behavior over hidden abstractions.

### Scalability

* Build UI that still works with large member lists and long attendance history.
* Support pagination, filtering, searching, sorting.
* Avoid patterns that degrade heavily as data grows.

### Accessibility

* Full keyboard navigation where practical.
* Inputs must have labels.
* Semantic HTML first.
* Good color contrast.
* Clear focus states.
* Do not rely only on color to communicate status.

## Recommended Stack

* Next.js (App Router)
* TypeScript
* Tailwind CSS
* shadcn/ui
* React Hook Form
* Zod
* TanStack Query (recommended for server state)
* Playwright
* Vitest
* Testing Library

## Project Structure

```txt
frontend/
  src/
    app/
      admin/
      check-in/
      login/
    components/
      ui/
      common/
      forms/
      members/
      attendance/
      trainings/
      dashboard/
    features/
    hooks/
    lib/
      api/
      auth/
      validations/
      utils/
      constants/
    styles/
    types/
    tests/
  public/
```

## Folder Responsibilities

### app/

Route entry points, layouts, loading states, error states.
Keep route files thin.

### components/

Reusable UI pieces.

* `ui/` base primitives
* `common/` shared composed components
* feature folders for domain-specific UI

### features/

Feature-level orchestration when logic spans multiple components.

### lib/api/

All HTTP/API communication lives here.
No scattered fetch calls across UI.

### hooks/

Reusable React hooks only.
Do not hide critical business logic in hooks.

### validations/

Zod schemas for forms and input validation.

### types/

Shared frontend types and DTO mirrors.

## Architecture Rules

### Separation of Concerns

* UI rendering belongs in components.
* Data fetching belongs in API/query layers.
* Form state belongs in forms/hooks.
* Business rules should remain in backend whenever possible.
* Utilities should be pure and reusable.

### Server vs Client Components

* Prefer server components by default.
* Use client components only when interactivity is required.
* Do not add `use client` unnecessarily.

### State Management

Prefer this order:

1. Local component state
2. URL/search params
3. Server cache state (TanStack Query)
4. Shared context only when truly needed
5. External global store only if justified

Avoid global state for local problems.

## UI Standards

### General UX

* Show loading states.
* Show empty states.
* Show actionable error states.
* Confirm destructive actions.
* Preserve user context after actions when possible.
* Keep forms short and clear.

### Consistency

* Reuse spacing, typography, buttons, dialogs, tables.
* Use shared patterns for CRUD pages.
* Use consistent toast/notification behavior.

### Mobile Use

The check-in flow must be excellent on phones/tablets.
Large tap targets, clear inputs, fast feedback.

## Data Tables

Admin tables should support when useful:

* Search
* Sort
* Filter
* Pagination
* Loading skeletons
* Empty states
* Row actions
* Responsive overflow handling

## Forms Standards

* Use React Hook Form + Zod.
* Validate before submit.
* Disable submit while submitting.
* Inline error messages.
* Preserve values when safe.
* Reset only when it improves UX.
* Use correct input types.

## API Rules

* Centralize endpoints in `lib/api`.
* Use typed request/response models.
* Handle network failures gracefully.
* Never trust frontend validation alone.
* Use environment variables for base URLs.
* Standardize error mapping.

Example structure:

```txt
lib/api/members.ts
lib/api/attendance.ts
lib/api/trainings.ts
```

## Security Rules

* Never expose secrets in client code.
* Respect role-based access rules.
* Hide admin UI when unauthorized.
* Sanitize user-generated content if rendered.
* Avoid leaking sensitive data in logs.

## Performance Rules

* Minimize re-renders.
* Memoize only when beneficial.
* Lazy-load heavy modules.
* Use pagination for large datasets.
* Optimize images/assets.
* Avoid unnecessary client-side data waterfalls.
* Measure before premature optimization.

## Design System / Color Theme

Use the default product theme unless explicitly changed.

* Background: `#0F172A` (Slate 900)
* Surface: `#111827`
* Card: `#1F2937`
* Primary Accent: `#2563EB`
* Secondary Accent: `#14B8A6`
* Success: `#22C55E`
* Warning: `#F59E0B`
* Error: `#EF4444`
* Text Primary: `#F9FAFB`
* Text Secondary: `#9CA3AF`

### Theme Usage Rules

* Primary accent for main actions, active states, links, selected items.
* Secondary accent for supporting highlights and secondary actions.
* Success for completed actions and active membership states.
* Warning for expiring memberships or caution states.
* Error for destructive actions, failures, expired status.
* Use text secondary for muted labels and helper text.
* Maintain strong contrast and readability.
* Do not introduce random colors outside the system.

## Styling Rules

* Use Tailwind utility classes.
* Prefer reusable components over repeated long class strings.
* Keep spacing consistent.
* Use design tokens/theme values where available.
* Avoid one-off styles unless justified.

## Testing Standards

Every meaningful feature requires tests.

### Unit Tests

Test:

* Utilities
* Validation schemas
* Complex components
* Hooks with logic
* State transformations

### Component Tests

Test:

* Rendering states
* User interactions
* Validation errors
* Conditional UI

### E2E Tests (Playwright)

Critical flows:

* Admin login
* Create/edit member
* Membership update
* Create training session
* Member PIN check-in
* View attendance
* Prevent duplicate or invalid flows

## Definition of Done

A frontend task is complete only when:

* Feature works correctly
* UI matches requirements
* Responsive where needed
* Loading/empty/error states handled
* Types are correct
* Lint passes
* Tests added/updated
* No obvious accessibility issues
* Code is maintainable

## Do Not Do

* Do not use `any` without strong reason.
* Do not place fetch logic inside random components.
* Do not create giant components.
* Do not duplicate form logic.
* Do not overuse context/global state.
* Do not ignore edge cases.
* Do not ship placeholder TODO logic as complete work.
* Do not add libraries casually.

## Agent / Developer Workflow

Before coding:

* Understand existing patterns.
* Read surrounding files.
* Identify impact areas.

While coding:

* Keep changes focused.
* Reuse existing components.
* Write tests with feature changes.

Before finishing:

* Run lint
* Run tests
* Run build
* Self-review for clarity and maintainability
