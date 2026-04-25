# mvp-scope.md

## Purpose

Define the exact scope of the first usable release (MVP) for the Jiu Jitsu academy membership system.

The MVP should solve the academy's core operational problems with the smallest reliable feature set.

---

## MVP Goals

* Manage members in one system
* Track membership status and expiry
* Allow fast PIN-based check-in
* Record accurate attendance
* Give admin operational visibility
* Provide a stable foundation for future growth

---

## Primary Users

* Admin

> Member self-service is out of scope for MVP unless explicitly added later.

---

## In Scope (P0 - Must Have)

## Authentication & Access

* Admin login
* Role-based authorization
* Protected admin routes
* Secure password storage
* JWT access token + refresh token flow
* Secure admin session handling

## Member Management

* Create member
* Edit member details
* View member profile
* Search members
* Filter by status
* Activate/deactivate member
* Reset member PIN

## Membership Management

* Create membership plans
* Create membership
* Renew membership
* Pause membership
* Resume membership
* Cancel membership
* View membership history
* Show start/end dates
* Show active/expired/paused status

## Sessions & Check-In

* Create training session/class
* Edit session/class
* Set date/time/capacity
* View upcoming sessions
* Session capacity management
* PIN-based member check-in
* Public check-in page
* Session selection for check-in
* Validate active membership before check-in
* Block check-in when session is full
* Prevent duplicate check-in for same session
* Manual attendance correction by admin

## Attendance Tracking

* Attendance history per member
* Attendance list per session
* Basic attendance counts

## Dashboard

* Total active members
* Expiring memberships
* Today's attendance
* Recent activity summary
* Quick alerts

## Reporting (Basic)

* Attendance by date range
* Expired memberships list
* Active members list
* Members report
* Expiring memberships report
* CSV export for attendance report
* CSV export for active members report
* CSV export for expiring memberships report

---

## Nice To Have (P1 - If Time Allows)

* Notes on member profile
* Member photo/avatar
* Improved dashboard charts
* Email reminders for expiring memberships
* Advanced filters
* Soft delete recovery tools

---

## Out Of Scope (Post-MVP / P2)

* Member mobile app
* Member self-service portal
* Online payments
* Subscription billing automation
* Push notifications
* Public class booking system
* Waitlists
* Advanced analytics
* Multi-location support
* Public marketing website
* Native mobile apps
* Integrations with accounting tools
* Attendance correction audit trail
* Bulk member import via CSV
* Staff permissions
* Advanced analytics
* Messaging and reminders
* QR code check-in
* Kiosk mode
* Push notifications

---

## Delivery Requirements For MVP

These items support successful MVP delivery but are not part of the user-facing product scope.

## Quality & Operations

* Logging baseline
* Error handling standard
* Automated tests for critical flows
* CI pipeline baseline
* Dockerized local development

---

## Acceptance Criteria

The MVP is ready when admin can:

* Log in securely
* Add and manage members
* Assign and renew memberships
* Check members into sessions using PIN
* View accurate attendance history
* See expiring memberships
* Use the system reliably in daily operations

---

## Success Metrics

* Member check-in completed in under 10 seconds
* New member created in under 2 minutes
* Duplicate attendance prevented in normal flows
* Key pages load quickly on standard hardware
* Admin can run daily operations without spreadsheets

---

## Change Control

Any new feature request during MVP should be classified as:

* P0 = required now
* P1 = add only if core scope complete
* P2 = backlog after launch

Protect MVP scope from uncontrolled expansion.
