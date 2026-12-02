# Plan: Primerjava z drugimi sistemi (US-14)

Glej [spec.md](spec.md). Sledi vzorcu `add-api-endpoint`/`add-angular-view` skillov.

## Backend

### `Services/BenchmarkRules.cs` (statičen razred, čiste funkcije)

- `record InstallationLocation(Guid Id, decimal Latitude, decimal Longitude, decimal RatedPowerKw)` - pomožni DTO, da Rules ne pozna EF entitet.
- `DistanceKm(decimal lat1, decimal lon1, decimal lat2, decimal lon2) -> double` - haversine formula.
- `FindComparable(InstallationLocation target, IEnumerable<InstallationLocation> candidates, double maxDistanceKm = 20, double powerTolerance = 0.2) -> List<Guid>` - izloči sisteme brez lokacije (`Lat==0 && Lon==0`), z `RatedPowerKw <= 0`, in tiste zunaj razpona moči/razdalje.
- `Compare(decimal ownKwhPerKw, IReadOnlyList<decimal> groupKwhPerKw, int minGroupSize = 3) -> (decimal? GroupAvg, int Count, string? Warning)` - če `groupKwhPerKw.Count < minGroupSize`, vrne `(null, Count, "Premalo primerljivih sistemov za zanesljivo primerjavo.")`.

### `Services/ProductionService.cs` - mala razširitev

Dodaj `public static (DateTime From, DateTime To) Window(string period, DateTime now)`, ki uporabi obstoječa zasebna `Slots`/`NextSlot` (brez podvajanja logike obdobij) - uporabi ga tudi `BenchmarkService`.

### `Services/BenchmarkService.cs` (`class BenchmarkService(AppDbContext db)`)

```csharp
public async Task<BenchmarkResult> Get(Installation installation, string period, DateTime now)
{
    if (installation.Latitude == 0 && installation.Longitude == 0)
        return new BenchmarkResult(period, 0, null, 0, "Lokacija sistema ni nastavljena, primerjave ni mogoče izračunati.");

    var (from, to) = ProductionService.Window(period, now);
    var candidates = await db.Installations
        .Where(i => i.Id != installation.Id)
        .Select(i => new InstallationLocation(i.Id, i.Latitude, i.Longitude, i.RatedPowerKw))
        .AsNoTracking().ToListAsync();
    var target = new InstallationLocation(installation.Id, installation.Latitude, installation.Longitude, installation.RatedPowerKw);
    var comparableIds = BenchmarkRules.FindComparable(target, candidates);

    var ownKwh = await KwhInWindow(installation.Id, from, to);
    var groupKwhPerKw = new List<decimal>();
    foreach (var id in comparableIds)
    {
        var kwh = await KwhInWindow(id, from, to);
        var power = candidates.First(c => c.Id == id).RatedPowerKw;
        groupKwhPerKw.Add(kwh / power);
    }

    var ownKwhPerKw = installation.RatedPowerKw > 0 ? ownKwh / installation.RatedPowerKw : 0;
    var (avg, count, warning) = BenchmarkRules.Compare(ownKwhPerKw, groupKwhPerKw);

    return new BenchmarkResult(period, ownKwhPerKw, avg, count, warning);
}

private async Task<decimal> KwhInWindow(Guid installationId, DateTime from, DateTime to)
{
    var panelIds = db.Devices.Where(d => d.InstallationId == installationId && d.Type == DeviceType.Panel).Select(d => d.Id);

    return await db.Measurements
        .Where(m => panelIds.Contains(m.DeviceId) && m.Timestamp >= from && m.Timestamp < to)
        .SumAsync(m => (decimal?)m.ProductionKwh) ?? 0;
}
```

`BenchmarkResult` je `record` v `Models/` (ali ob controllerju, glede na obstoječi vzorec `Savings`/`ProductionComparison`).

### Controller

V `InstallationsController.cs` (dodaj `BenchmarkService benchmark` v primarni konstruktor):

```csharp
[HttpGet("{id:guid}/benchmark")]
public async Task<ActionResult<BenchmarkResult>> GetBenchmark(Guid id, string period = "mesec")
{
    if (IsTechnician)
        return Forbid();
    if (!ProductionService.Periods.Contains(period))
        return BadRequest("Neveljavno obdobje.");

    var installation = await Visible().AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
    if (installation is null)
        return NotFound();

    return await benchmark.Get(installation, period, DateTime.UtcNow);
}
```

Registracija v `Program.cs`: `builder.Services.AddScoped<BenchmarkService>();`.

### Testi (`backend/SolarGuard.Api.Tests/BenchmarkRulesTests.cs`)

- `DistanceKm_KnownTwoPoints_ReturnsExpectedKm` (npr. Ljubljana-Maribor ~95 km, toleranca)
- `FindComparable_ExcludesTooFarOrDifferentPower`
- `FindComparable_ExcludesSystemsWithoutLocation`
- `Compare_FewerThanMinGroupSize_ReturnsWarningAndNullAverage`
- `Compare_EnoughSystems_ReturnsAverage`

## Frontend

- `frontend/src/services/dtos/benchmark.ts` - `BenchmarkResult` interface.
- `frontend/src/services/benchmark-service.ts` - `get(installationId, period) -> Observable<BenchmarkResult>`.
- `frontend/src/components/benchmark-card/` (`.ts`/`.html`/`.spec.ts`) - vzorec kot `savings-card` (brez samodejnega osveževanja ni potrebno, lahko enkratni `load()` ob spremembi `installationId`/`period`), izbira obdobja (4 gumbi/dropdown), prikaz `ownKwhPerKw`/`groupAvgKwhPerKw`/`warning`.
- `system-detail-view.ts`/`.html`: dodaj `BenchmarkCard` v `imports` in predlogo, poleg `savings-card`.

## Vrstni red implementacije (glej tasks.md)

1. `BenchmarkRules` + testi.
2. `ProductionService.Window` razširitev (brez podvajanja logike).
3. `BenchmarkService`, `BenchmarkResult`, registracija v DI.
4. Endpoint v `InstallationsController`.
5. `dotnet format`/`dotnet test` zeleno.
6. Frontend: `benchmark-service`, `benchmark-card`, vključitev v `system-detail-view`.
7. `npm run lint`/`ng test` zeleno.
8. Ročni preizkus v `docker compose up --build` **pred** merge-em (nauk iz US-13 - EF Core/Npgsql napak enotski testi ne zajamejo).
