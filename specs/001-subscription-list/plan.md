# Implementation Plan: Subscription List MVP

**Branch**: `001-subscription-list` | **Date**: 2026-12-19 | **Spec**: [spec.md](./spec.md)

## Summary

Deliver the single-user subscription workflow: add a feed URL, show the full list, and
retain subscriptions across application restarts. The ASP.NET Core API will own subscription
data and persist it in a local SQLite database. The Blazor WebAssembly UI will use the API to
add and retrieve subscriptions. Feed fetching, parsing, and item display remain out of scope.

## Technical Context

**Language/Version**: C# / .NET 11 (SDK 11.0.101 is installed)

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, EF Core 11 SQLite provider
(`Microsoft.EntityFrameworkCore.Sqlite`), xUnit, `Microsoft.AspNetCore.Mvc.Testing`

**Storage**: SQLite database file in the user's local application-data directory; no separate
database server

**Testing**: xUnit; API integration tests use isolated SQLite databases, and UI/API behavior
is verified with the local end-to-end quickstart

**Target Platform**: Local development on Windows, macOS, and Linux

**Project Type**: Web application (ASP.NET Core API + Blazor WebAssembly frontend)

**Performance Goals**: No strict latency service-level objective; support responsive
single-user local add/list interactions

**Constraints**: Single local user; no feed-source network requests, parsing, or feed-item
display; SQLite must work cross-platform; database files stay outside source control; only
the configured frontend origin is allowed by CORS

**Scale/Scope**: One user, one local database, one `Subscription` entity, and two API
operations (list and add)

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle / Constraint | Status | Plan alignment |
|---|---|---|
| MVP Scope and Incremental Delivery | PASS | Add/list plus approved local persistence only; feed operations and unrelated enhancements remain excluded. |
| Security by Default | PASS | Reject blank input, constrain CORS to configured frontend origins, keep the database local, and make no feed-source requests. |
| Maintainable Separation of Concerns | PASS | API owns persistence and business rules; Blazor owns presentation and user interaction. |
| Test and Verification Discipline | PASS | Focused unit/API tests use SQLite; end-to-end checks verify persistence after restart without external feeds. |
| Code Quality and Operational Clarity | PASS | Use explicit API contracts, configuration-based origins/paths, standard migrations, and remove/verify template demo pages before UI feature work. |
| Security and Technology Constraints | PASS | Use SQLite, not SQL Server LocalDB; retain the ASP.NET Core + Blazor architecture and exclude feed fetching/parsing. |
| Development Workflow and Quality Gates | PASS | Build, targeted tests, both app processes, CORS/API communication, and root-route uniqueness are verified in the local guide. |

**Pre-design gate**: PASS. The user explicitly approved the SQLite persistence scope change;
the feature specification and constitution have been updated to match.

**Post-design gate**: PASS. The design below preserves the approved scope and meets the
constitution's architecture, security, testing, and cross-platform requirements.

## Project Structure

### Documentation (this feature)

```text
specs/001-subscription-list/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── subscriptions.openapi.yaml
└── tasks.md
```

### Source Code (repository root)

```text
backend/
├── RSSFeedReader.Api/
│   ├── Data/
│   │   ├── DatabasePathProvider.cs
│   │   └── SubscriptionDbContext.cs
│   ├── Models/
│   │   └── Subscription.cs
│   ├── Dtos/
│   │   ├── AddSubscriptionRequest.cs
│   │   └── SubscriptionResponse.cs
│   ├── Services/
│   │   └── SubscriptionService.cs
│   ├── Controllers/
│   │   └── SubscriptionsController.cs
│   ├── Migrations/
│   └── Program.cs
└── RSSFeedReader.Api.Tests/
    ├── Integration/
    │   ├── SubscriptionApiFactory.cs
    │   ├── SubscriptionsGetTests.cs
    │   └── SubscriptionsPostTests.cs
    └── Unit/

frontend/
└── RSSFeedReader.UI/
    ├── Pages/
    │   └── Subscriptions.razor
    ├── Models/
    │   ├── AddSubscriptionRequest.cs
    │   └── SubscriptionDto.cs
    ├── Services/
    │   └── SubscriptionApiClient.cs
    ├── Layout/
    │   └── NavMenu.razor
    └── wwwroot/
        └── appsettings.json
```

**Structure Decision**: Use the backend/frontend split documented for this project. The
backend owns the SQLite context, migration, and subscription API. The frontend calls the
backend through a small typed client. Tests live with the backend API project in a separate
test project. Remove template demo pages and duplicate root routes before implementing the
subscription screen.
