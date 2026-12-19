# Tasks: Subscription List MVP

**Input**: Design documents from `specs/001-subscription-list/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`,
`contracts/subscriptions.openapi.yaml`, `quickstart.md`

**Tests**: Focused API integration tests are included because the project constitution
requires backend coverage for MVP API behavior and local end-to-end verification.

**Organization**: Tasks are grouped by user story to enable independent implementation and
testing of each story.

## Phase 1: Setup

**Purpose**: Create the solution and project scaffolding described in `plan.md`.

- [X] T001 Create the `RSSFeedReader.sln` solution file at the repository root.
- [X] T002 [P] Create the .NET 11 API and xUnit test projects at `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` and `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`.
- [X] T003 [P] Create the .NET 11 Blazor WebAssembly project at `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`.
- [X] T004 Add the API, API test, and UI projects to `RSSFeedReader.sln` and add the API project reference to `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`.

---

## Phase 2: Foundational

**Purpose**: Complete cross-story storage, configuration, and test prerequisites.

**⚠️ CRITICAL**: Complete this phase before implementing either user story.

- [X] T005 [P] Remove Blazor template demo pages `Home.razor`, `Counter.razor`, and `Weather.razor` from `frontend/RSSFeedReader.UI/Pages/`, remove their links from `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, and remove generated WeatherForecast API and placeholder test files under `backend/RSSFeedReader.Api/` and `backend/RSSFeedReader.Api.Tests/`.
- [X] T006 [P] Add `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`, and the matching .NET 11 `dotnet-ef` tool manifest in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` and `.config/dotnet-tools.json`.
- [X] T007 Implement `Subscription.Id` and `Subscription.Url` as specified in [data-model.md](data-model.md#subscription) in `backend/RSSFeedReader.Api/Models/Subscription.cs` and map them in `backend/RSSFeedReader.Api/Data/SubscriptionDbContext.cs`.
- [X] T008 Implement the configurable per-user SQLite database path in `backend/RSSFeedReader.Api/Data/DatabasePathProvider.cs`, register the context and apply migrations at API startup in `backend/RSSFeedReader.Api/Program.cs`, and create the initial schema migration under `backend/RSSFeedReader.Api/Migrations/`.
- [X] T009 Configure API CORS to allow only configured frontend origins in `backend/RSSFeedReader.Api/Program.cs` and `backend/RSSFeedReader.Api/appsettings.Development.json`; align backend and frontend launch URLs in their `Properties/launchSettings.json` files and set the API base URL in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`.
- [X] T010 Add `Microsoft.AspNetCore.Mvc.Testing` and create `SubscriptionApiFactory` in `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj` and `backend/RSSFeedReader.Api.Tests/Integration/SubscriptionApiFactory.cs` to configure an isolated SQLite database path and support API host creation for integration tests.

**Checkpoint**: Solution builds, SQLite initializes outside the repository, CORS is scoped to
the configured UI origins, and API tests can use an isolated database.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1)

**Goal**: Accept a feed URL and show a newly added subscription immediately, without
fetching or parsing the feed.

**Independent Test**: With an empty test database, submit a non-empty URL through the UI and
confirm it appears immediately. Empty input and duplicate input leave the list unchanged and
show user feedback.

### Tests for User Story 1

- [X] T011 [US1] Write API integration tests for `POST /api/subscriptions` returning `201`, rejecting blank input with `400`, and reporting an exact duplicate with `409` in `backend/RSSFeedReader.Api.Tests/Integration/SubscriptionsPostTests.cs`; verify these tests fail before implementation.

### Implementation for User Story 1

- [X] T012 [US1] Create API request and response DTOs matching `contracts/subscriptions.openapi.yaml` in `backend/RSSFeedReader.Api/Dtos/AddSubscriptionRequest.cs` and `backend/RSSFeedReader.Api/Dtos/SubscriptionResponse.cs`.
- [X] T013 [P] [US1] Implement add and duplicate handling for `Subscription.Url` according to [data-model.md](data-model.md#subscription) in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`.
- [X] T014 [P] [US1] Create the frontend request/response DTOs in `frontend/RSSFeedReader.UI/Models/AddSubscriptionRequest.cs` and `frontend/RSSFeedReader.UI/Models/SubscriptionDto.cs`, then implement and register `SubscriptionApiClient.AddAsync` in `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs` and `frontend/RSSFeedReader.UI/Program.cs`.
- [X] T015 [US1] Register `SubscriptionService` and implement `POST /api/subscriptions` with the contract status codes and responses in `backend/RSSFeedReader.Api/Program.cs` and `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- [X] T016 [US1] Implement the add form, immediate list update, and visible empty/duplicate feedback in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.

**Checkpoint**: The user can add a URL and see it immediately; the API tests pass and no
feed-source request is made.

---

## Phase 4: User Story 2 - View the Subscription List (Priority: P1)

**Goal**: Load saved subscriptions, show an empty state when none exist, and retain the list
across application restarts.

**Independent Test**: Seed an isolated SQLite database with subscriptions, start the API and
UI, and confirm the complete list appears in insertion order. Restart the API and confirm
the subscriptions remain; an empty database produces the empty-list state.

### Tests for User Story 2

- [X] T017 [P] [US2] Write API integration tests for `GET /api/subscriptions` returning an empty array, preserving insertion order, and returning file-backed data after API host recreation in `backend/RSSFeedReader.Api.Tests/Integration/SubscriptionsGetTests.cs`; verify these tests fail before implementation.

### Implementation for User Story 2

- [X] T018 [US2] Implement listing in insertion order by `Subscription.Id` according to [data-model.md](data-model.md#subscription) in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`.
- [X] T019 [US2] Implement `GET /api/subscriptions` with the response shape from `contracts/subscriptions.openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- [X] T020 [US2] Implement `SubscriptionApiClient.GetAllAsync` for `GET /api/subscriptions` in `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs`.
- [X] T021 [US2] Load subscriptions when `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` opens and render both the saved list and empty-list state.

**Checkpoint**: The UI reloads saved subscriptions after restart, displays the empty state
when appropriate, and preserves insertion order.

---

## Phase 5: Polish & Cross-Cutting Verification

**Purpose**: Verify the full MVP and constitution quality gates.

- [X] T022 Run the builds, API integration tests, and all add/list, error-feedback, CORS, restart-persistence, route, and no-feed-network checks in `specs/001-subscription-list/quickstart.md`; resolve failures and update that guide if required.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; T002 and T003 can run in parallel after T001.
- **Foundational (Phase 2)**: Depends on Setup. T005 and T006 can run in parallel; the
  remaining tasks follow the storage, configuration, and test-harness dependencies.
- **User Stories (Phases 3-4)**: Depend on the Foundational phase.
- **Polish (Phase 5)**: Depends on both user stories.

### User Story Dependencies

- **User Story 1 (P1)**: Starts after the foundation. The POST tests precede implementation;
  DTOs precede service/client work; the controller and UI follow their respective service
  and client.
- **User Story 2 (P1)**: Starts after the foundation and can be verified against a seeded
  database without first performing US1. Its GET tests precede GET implementation. Since the
  service, controller, client, and page files are shared with US1, implement the US2 code
  after the corresponding US1 code to avoid conflicting edits.

### Within Each User Story

- Write and observe the API tests failing before implementing the behavior.
- Keep EF persistence and validation in backend services; keep HTTP contracts in controllers
  and user interaction in the Blazor page.
- Complete each checkpoint before moving on.

### Parallel Opportunities

- T002 and T003 can run in parallel after T001 because they create separate project trees.
- T005 and T006 can run in parallel because they touch separate frontend and backend files.
- After T012, T013 and T014 can run in parallel because they implement different backend and
  frontend files against the agreed API contract.
- T017 can be authored independently of US1 implementation using its isolated file-backed
  database fixture; US2 implementation remains sequenced after US1 where files overlap.

---

## Parallel Examples

```text
# After T001, scaffold backend and frontend separately:
Task: T002 Create the API and API test projects under backend/
Task: T003 Create the Blazor WebAssembly project under frontend/

# After T012, implement independent service/client work:
Task: T013 Implement the backend add service
Task: T014 Implement the frontend add API client
```

---

## Implementation Strategy

### MVP Delivery

1. Complete Setup and Foundational phases.
2. Complete User Story 1 to deliver the add-subscription vertical slice.
3. Validate US1 independently against its empty, accepted, and duplicate cases.
4. Complete User Story 2 to load the persisted list and empty state after startup.
5. Run the full quickstart, including restart persistence and no-feed-network verification.

Both P1 stories are required for the complete MVP; US1 is the first demonstrable increment.

### Incremental Delivery

1. Build the projects and shared SQLite/test foundation.
2. Add the US1 workflow and verify it independently.
3. Add the US2 persisted-list loading workflow and verify it independently.
4. Complete cross-platform/local quality checks without adding deferred feed features.

## Notes

- Every task uses the required checkbox, sequential ID, optional parallel marker, story label
  where applicable, and concrete file path.
- Field constraints are defined in `data-model.md`; implementation tasks cite the canonical
  `Subscription.Id` and `Subscription.Url` definitions instead of redefining them.
- SQLite migration startup is scoped to this local single-user MVP; a deployed product needs
  an explicitly reviewed migration strategy.
