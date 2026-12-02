---
name: add-api-endpoint
description: Use when adding a new REST endpoint to the SolarGuard backend (backend/SolarGuard.Api) - e.g. a new resource, a new action on an existing controller, or an export/report endpoint. Follows the project's Controller + Service + Rules split so business logic stays unit-testable.
---

# Add a backend API endpoint

SolarGuard splits backend logic into three layers per feature. Keep that split - it is why `backend/SolarGuard.Api.Tests` can unit-test business rules without a database.

1. **`Services/<Ime>Rules.cs`** - `static class`, pure functions only (no DB, no HTTP, no `DateTime.Now` - pass `now`/data in as parameters). This is what gets unit tested. See `SavingsRules.cs` for the pattern.
2. **`Services/<Ime>Service.cs`** - regular class with constructor-injected `AppDbContext db` (primary-constructor syntax: `class XService(AppDbContext db)`). Loads data with EF Core (`AsNoTracking()` for reads), calls the `Rules` class, returns the result. Register it in `Program.cs` with `builder.Services.AddScoped<XService>();`.
3. **`Controllers/<Ime>Controller.cs`** - thin. `[Route("api/<ime>")]`, inherits `OwnedController(db)` if the data is scoped to the logged-in user's installations (use `OwnDevices()`/`OwnInstallations()` helpers there), otherwise plain `ControllerBase`. Injects the Service, maps to a DTO record, no business logic here.

DTOs are `record` types - put response shapes in the controller file or a nearby `dtos`-style file, matching how the controller you're closest to already does it (see `AlarmView` in `AlarmsController.cs`).

## Steps

1. Read the relevant user story in `docs/05-uporabniske-zgodbe.md` for the acceptance criteria.
2. Write `<Ime>Rules.cs` first, with unit tests in `backend/SolarGuard.Api.Tests/<Ime>RulesTests.cs` (xUnit, `[Fact]`/`[Theory]`, see `SavingsRulesTests.cs`). Cover edge cases from the acceptance criteria (empty input, boundary values).
3. Write `<Ime>Service.cs`, register it in `Program.cs`.
4. Write the controller action. Add `[Authorize]` / role checks matching how similar endpoints in the same resource area already restrict access.
5. If the endpoint needs a new DB column/table, add an EF Core migration (`dotnet ef migrations add <Name>` from `backend/SolarGuard.Api`) - do not hand-edit existing migrations.
6. Run `dotnet format --verify-no-changes` and `dotnet test SolarGuard.Api.Tests/SolarGuard.Api.Tests.csproj` from `backend/` before considering the endpoint done.
7. **Manually exercise the endpoint in `docker compose up --build` (or at least check the container log) before opening the PR.** Unit tests on `*Rules.cs` are pure functions and never touch EF Core/Npgsql, so they miss a class of real bugs found this way in practice:
   - `OrderBy`/`ThenBy` applied *after* `Select`-ing into a custom `record` fails with "LINQ expression could not be translated" - order on the raw entity/anonymous type first, project into the record last.
   - A `DateTime` built from `DateOnly.ToDateTime(...)` has `Kind=Unspecified`; Npgsql rejects it for `timestamp with time zone` columns ("only UTC is supported") - wrap it in `DateTime.SpecifyKind(..., DateTimeKind.Utc)` before it reaches a query.
