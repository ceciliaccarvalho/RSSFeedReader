# Research: Subscription List MVP

## Decision 1: Persist subscriptions in SQLite through EF Core

**Decision**: Use the Microsoft-maintained `Microsoft.EntityFrameworkCore.Sqlite` provider
with the same EF Core major version as the application.

**Rationale**: The official EF Core provider catalog lists SQLite support for EF Core 10 and
11 and identifies the provider as maintained by the EF Core project. SQLite needs no separate
database server, which keeps the local single-user app usable on macOS as well as Windows and
Linux. The installed SDK is .NET 11.0.101, so the plan targets .NET 11 and EF Core 11.

**Alternatives considered**:

- SQL Server LocalDB: rejected because LocalDB is Windows-specific and not suitable for this
  macOS development environment.
- In-memory collections: rejected because subscriptions must remain after the application
  restarts.
- EF Core InMemory provider: rejected because it is not durable application storage.

## Decision 2: Store the database in the OS application-data directory

**Decision**: Resolve the database file under the current user's local application-data
directory, create the application subdirectory when needed, and keep the path configurable
for tests and local overrides. Do not put the database in the repository or frontend static
assets.

**Rationale**: This preserves subscriptions across restarts without requiring a database
server, checking a generated database into source control, or depending on the process's
working directory. Use the OS-specific local application-data location so each supported
platform gets a conventional per-user location.

**Alternatives considered**:

- Repository-relative database file: rejected because its location varies with working
  directory and it risks accidentally committing user data.
- Remote or separately managed database: rejected as unnecessary for the single-user MVP.

## Decision 3: Use EF Core migrations for schema creation and updates

**Decision**: Commit the initial migration and apply pending migrations during local API
startup for this single-user application. Review generated migrations and keep schema changes
focused. Document that production deployment would require an explicit migration strategy
rather than assuming startup migration remains appropriate.

**Rationale**: The app is designed for local single-user use, where automatic local schema
setup avoids a separate database setup step. Microsoft documents runtime migration as an
available strategy with tradeoffs and notes that it is not ideal for production deployment.
SQLite does not support EF Core idempotent migration scripts, so the MVP should use the
provider's migration mechanism rather than assume those scripts are available.

**Alternatives considered**:

- Manual `dotnet ef database update` as a user setup step: workable, but adds a tool and
  manual step to each local setup.
- Production migration bundle or reviewed SQL deployment: appropriate for a later deployed
  product, not needed by this local MVP.

## Decision 4: Test using SQLite rather than an EF fake

**Decision**: Run API persistence tests against isolated SQLite databases. Use a uniquely
named temporary SQLite file for restart-persistence scenarios and an isolated open in-memory
SQLite connection for tests that do not need file persistence. Do not use the EF Core
InMemory provider as a substitute for relational behavior.

**Rationale**: The tests exercise the actual selected database provider and its constraints.
Microsoft's EF Core testing guidance explains that providers behave differently and that
SQLite in-memory databases are useful isolated test databases. Restart persistence must be
tested against a file because an in-memory database cannot prove durability.

**Alternatives considered**:

- Mocking `DbContext`/`DbSet`: rejected because the tests would not verify SQLite query or
  uniqueness behavior.
- Depending on an external live feed: rejected because the MVP must not fetch feeds and tests
  must not depend on external network services.

## Decision 5: Keep external behavior to list and add

**Decision**: Expose `GET /api/subscriptions` and `POST /api/subscriptions`; return
subscriptions in insertion order. Reject blank values, report duplicates without adding a
second row, and do not validate URL reachability or feed format.

**Rationale**: This meets the approved add/list scope, makes duplicates and empty submissions
observable, and deliberately avoids feed-network behavior.

**Alternatives considered**:

- Feed refresh, feed parsing, removal, or persistence of feed items: deferred beyond this
  MVP.

## References

- Microsoft, [SQLite Database Provider - EF Core](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/)
- Microsoft, [Database Providers - EF Core](https://learn.microsoft.com/en-us/ef/core/providers/)
- Microsoft, [Applying Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- Microsoft, [Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
