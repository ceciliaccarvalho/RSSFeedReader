<!--
Sync Impact Report:
- Version change: 1.0.0 -> 2.0.0
- Modified principles: I. MVP Scope and Incremental Delivery (in-memory state replaced with local SQLite persistence)
- Added sections: none
- Removed sections: none
- Follow-up TODOs: none; approved MVP persistence scope change
-->

# RSS Feed Reader Constitution

## Core Principles

### I. MVP Scope and Incremental Delivery

Deliver only the behavior required by the MVP: add a feed subscription by URL, display the
subscription list, and retain subscriptions locally between application sessions. The MVP
MUST use SQLite for subscription persistence and MUST NOT add feed fetching, parsing,
removal, or other post-MVP features without an approved scope change. Each implementation
phase MUST leave the application buildable and usable for the MVP workflow; future
enhancements MUST be isolated so they do not require rewriting the subscription management
foundation.

**Rationale:** This project is a proof of concept, and a single local SQLite database meets
the approved persistence need without introducing a server database or unrelated features.

### II. Security by Default

All exposed APIs and configuration MUST validate inputs at trust boundaries, reject malformed
requests, and avoid exposing internal exception details or secrets. CORS MUST allow only the
configured frontend origins. Feed URLs MUST be represented and transmitted as validated
absolute URLs when network operations are introduced. External feed content MUST be parsed
with bounded resource use and rendered safely; HTML content MUST be sanitized before display.
Secrets MUST come from environment-specific configuration or secure stores and MUST NOT be
committed to source control.

**Rationale:** The initial local app is low risk, but feed fetching, HTML rendering,
persistence, and deployment will introduce network, content, and secret-management threats.

### III. Maintainable Separation of Concerns

The ASP.NET Core Web API MUST own backend data and future feed operations, while the Blazor
WebAssembly UI MUST own user interaction and presentation. Cross-layer contracts SHOULD be
explicit DTOs or models rather than exposing storage or framework-specific implementations.
Business rules MUST be isolated from UI components and HTTP plumbing, and shared code MUST
have a demonstrated reuse benefit. Changes MUST follow existing project structure and naming
conventions rather than introducing parallel patterns.

**Rationale:** Clear boundaries support the documented path from local subscription
persistence to future feed processing without a rewrite.

### IV. Test and Verification Discipline

Implementation MUST include focused automated tests for behavior introduced or changed.
At minimum, each MVP API behavior MUST have a backend test and the end-to-end MVP workflow
MUST be verifiable locally. When feed fetching is added, integration tests MUST cover
RSS and Atom success and failure paths. Tests MUST be deterministic and MUST NOT depend on
external network services. A release candidate MUST build cleanly, start without routing
errors, and have verified frontend-backend configuration.

**Rationale:** Small, executable checks prevent backend, CORS, routing, and UI contract
regressions from undermining the proof of concept.

### V. Code Quality and Operational Clarity

Code MUST be readable, typed, and straightforward; unnecessary abstractions, dependencies,
and premature optimization are prohibited. Public behavior and configuration MUST have clear
names and documentation. Errors MUST use consistent, user-safe responses and SHOULD include
correlation or diagnostic identifiers in logs where supported. Configuration keys for API
ports and frontend origins MUST be explicit and MUST NOT be hardcoded into application
components. The team MUST remove framework demo content before feature implementation and
verify that only one Razor page owns the `/` route.

**Rationale:** A clean, well-configured application is easier to test, maintain, and extend
across local platforms and future phases.

## Security and Technology Constraints

The project MUST use ASP.NET Core Web API and Blazor WebAssembly as the production architecture.
The MVP MUST use SQLite for subscription persistence and MUST NOT introduce HTTP feed clients
or syndication parsing. `System.ServiceModel.Syndication` MAY be added for basic RSS/Atom
parsing only in the Extended-MVP. SQL Server LocalDB MUST NOT be used; the local database
technology MUST run on macOS, Windows, and Linux without a separately managed database
server.

Backend and frontend ports MUST be coordinated through launch settings and frontend
configuration, and backend CORS MUST match the actual frontend origin. No credentials,
database files, or sensitive runtime data are to be committed. Network operations added after
MVP MUST enforce timeouts and cancellation, and all third-party packages MUST be reviewed for
license and security suitability.

## Development Workflow and Quality Gates

Every change MUST begin from the approved scope and preserve the MVP behavior unless that scope
is intentionally amended. Before implementation, developers MUST remove and verify removal of
Blazor template demo pages, remove demo navigation, and confirm routing has no conflicts.
Code review MUST verify scope compliance, security requirements, test coverage, and maintainable
boundaries. The final check for a phase MUST include clean build or build verification,
targeted tests, backend startup, frontend startup, and frontend-backend local connectivity.
Deferred features MUST remain documented as future scope rather than implemented implicitly.

## Governance

This Constitution supersedes informal project practices for architecture, security,
maintainability, testing, and MVP scope. Amendments require a written proposal, review of
stakeholder impact, updates to this document, and migration guidance when existing behavior or
contracts change. Semantic versioning applies: MAJOR for incompatible principle or governance
removals or redefinitions, MINOR for new principles or materially expanded requirements, and
PATCH for clarifying or non-semantic refinements. Compliance MUST be verified during design
reviews and implementation review, and unresolved violations MUST be documented with an
owner and due milestone.

**Version**: 2.0.0 | **Ratified**: 2026-12-19 | **Last Amended**: 2026-12-19
