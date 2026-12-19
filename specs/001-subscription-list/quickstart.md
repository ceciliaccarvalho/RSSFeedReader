# Quickstart: Subscription List MVP

This guide validates the add-and-list workflow, SQLite persistence, and the absence of feed
fetching. Commands assume a POSIX-compatible shell; use the documented project paths on
Windows PowerShell as appropriate.

## Prerequisites

- .NET 11 SDK
- The project restored successfully
- Ports configured consistently with backend launch settings, frontend launch settings,
  frontend API base URL, and backend CORS

## Build and test

From the repository root:

```sh
dotnet restore
dotnet test backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj
dotnet build backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet build frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

Expected: restore, tests, and both builds complete successfully.

## Start the application

Start the backend in one terminal:

```sh
dotnet run --project backend/RSSFeedReader.Api
```

Start the frontend in another terminal:

```sh
dotnet run --project frontend/RSSFeedReader.UI
```

Open the frontend URL shown by the app. Confirm that the subscriptions view loads and shows
the empty-list state before adding any URLs.

## Validate API behavior

List the initial subscriptions:

```sh
curl -i http://localhost:5151/api/subscriptions
```

Expected: `200 OK` with an empty JSON array when the local database has no subscriptions.

Add a feed URL:

```sh
curl -i -X POST http://localhost:5151/api/subscriptions \
  -H 'Content-Type: application/json' \
  -d '{"url":"https://example.com/feed.xml"}'
```

Expected: `201 Created` with the saved subscription and a `Location` header.

Repeat the POST with the same URL. Expected: `409 Conflict`; the list still contains one
copy. POST an empty or whitespace-only URL. Expected: `400 Bad Request`; the list is
unchanged.

## Validate UI and restart persistence

1. Add two distinct URLs in the UI and confirm both appear in insertion order.
2. Submit an empty value and confirm the list remains unchanged with visible guidance.
3. Submit the same URL twice and confirm there is only one entry and a duplicate indication.
4. Stop and restart the backend, then reload the frontend.
5. Confirm both subscriptions still appear.
6. Confirm the local database file is under the configured OS application-data directory,
   not in the repository.
7. Confirm browser network activity contains only requests to the local API and no requests
   to feed URLs.

Expected: the add/list workflow works, persists across restart, and never fetches feed
content.
