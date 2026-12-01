# Plan: Izvoz poročil (US-13)

Glej [spec.md](spec.md). Sledi vzorcu iz `add-api-endpoint` in `add-angular-view` skillov (Controller + Service + Rules; standalone Angular view s signali).

## Backend

### Odvisnosti

- `backend/SolarGuard.Api/SolarGuard.Api.csproj`: dodaj `<PackageReference Include="QuestPDF" Version="2025.*" />` (najnovejša stabilna). Na startu aplikacije (`Program.cs`) nastavi `QuestPDF.Settings.License = LicenseType.Community;`.

### Nove datoteke

**`Services/ReportRules.cs`** (statičen razred, čiste funkcije - enotsko testirano):
- `BuildCsv(IReadOnlyList<MeasurementRow> rows) -> string` - sestavi CSV besedilo (glava + vrstice, `;` ločilo, decimalke z vejico, `yyyy-MM-dd HH:mm` za čas). Prazen `rows` → samo glava.
- `DailyTotals(IEnumerable<HourlyProduction> hours) -> List<(DateOnly Day, decimal Kwh)>` - združi urne vsote v dnevne, urejeno po datumu.
- `TotalForPeriod(IEnumerable<HourlyProduction> hours, IReadOnlyList<ElectricityPriceChange> prices) -> (decimal Kwh, decimal Euros)` - vsota proizvodnje in prihranka za podano obdobje (podobno `SavingsRules.Calculate`, a brez day/month/year razdelitve - samo total za že filtrirano obdobje).

`MeasurementRow` je nov `record` (v `Models/` ali ob `ReportRules`): `(string DeviceSerial, DateTime Timestamp, decimal ProductionKwh, decimal Temperature)`.

**`Services/ReportPdfDocument.cs`** - implementacija `QuestPDF.Infrastructure.IDocument`. Sprejme pripravljene podatke (ime sistema, obdobje, `TotalForPeriod` rezultat, `DailyTotals` seznam) in jih izriše: naslov, povzetek, graf (QuestPDF `Canvas`/`Line` primitivi - preprost črtni graf dnevnih vsot) ali opozorilno besedilo, če je seznam dni prazen. To je formatiranje, ne poslovna logika - brez enotskih testov po vzorcu `*Rules.cs` (preveri se vizualno/integracijsko).

**`Services/ReportService.cs`** (`class ReportService(AppDbContext db)`):
- `GetMeasurementRows(Installation, DateTime from, DateTime to) -> List<MeasurementRow>` - naloži meritve vseh naprav sistema v obdobju, pridruži `Device.SerialNumber`, uredi po času.
- `GetCsv(Installation, from, to) -> string` - pokliče zgornje + `ReportRules.BuildCsv`.
- `GetPdf(Installation, from, to) -> byte[]` - naloži meritve + cene (kot `SavingsService`), izračuna `DailyTotals`/`TotalForPeriod`, zgradi `ReportPdfDocument`, pokliče `.GeneratePdf()`.

### Controller

V `Controllers/InstallationsController.cs` (ki že injecta `ProductionService`, `SavingsService`, `ForecastService` - dodaj `ReportService report` v primarni konstruktor):

```csharp
[HttpGet("{id:guid}/report")]
public async Task<IActionResult> GetReport(Guid id, DateOnly from, DateOnly to, string format)
{
    if (format != "pdf" && format != "csv")
        return BadRequest("Format mora biti 'pdf' ali 'csv'.");
    if (from > to)
        return BadRequest("Začetni datum mora biti pred končnim.");

    var installation = await Visible().AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
    if (installation is null)
        return NotFound();

    var fromUtc = from.ToDateTime(TimeOnly.MinValue);
    var toUtc = to.ToDateTime(TimeOnly.MaxValue);
    var slug = Slug(installation.Name);
    var fileName = $"porocilo_{slug}_{from:yyyy-MM-dd}_{to:yyyy-MM-dd}.{format}";

    if (format == "csv")
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(await report.GetCsv(installation, fromUtc, toUtc))).ToArray(), "text/csv", fileName);

    return File(await report.GetPdf(installation, fromUtc, toUtc), "application/pdf", fileName);
}
```

(`Slug` - majhna pomožna metoda: male črke, presledki → `-`, odstrani posebne znake; lahko gre v `ReportRules` kot čista funkcija in se enotsko testira.)

Registracija v `Program.cs`: `builder.Services.AddScoped<ReportService>();`.

### Testi (`backend/SolarGuard.Api.Tests/ReportRulesTests.cs`)

- `BuildCsv_NoRows_ReturnsHeaderOnly`
- `BuildCsv_FormatsDecimalWithCommaAndSemicolonDelimiter`
- `DailyTotals_SumsHoursPerDay`
- `TotalForPeriod_SumsProductionAndSavings`
- `Slug_ReplacesSpacesAndSpecialCharacters`

## Frontend

### Nove datoteke (`frontend/src/views/reports-view/`)

- `reports-view.ts` - standalone komponenta, signali: `installations`, `selectedId`, `from`, `to` (privzeto zadnjih 30 dni), `error`, `downloading`.
- `reports-view.html` - dropdown (`InstallationService.getAll()`), dva `<input type="date">`, dva gumba.
- `reports-view.spec.ts` - testi: privzeti datumi, validacija `from <= to`, klic prenosa.

### Nov servis `frontend/src/services/report-service.ts`

```ts
download(installationId: string, from: string, to: string, format: 'pdf' | 'csv'): Observable<Blob>
```

HTTP GET z `responseType: 'blob'` na `/api/installations/{id}/report?from=...&to=...&format=...`. Komponenta iz odziva naredi `URL.createObjectURL(blob)` in sproži prenos (`<a download>` trik, brez odpiranja novega zavihka).

### Routing

V `frontend/src/app/app.routes.ts` zamenjaj placeholder vrstico za `porocila`:

```ts
{ path: 'porocila', canActivate: ownerOrAdmin, loadComponent: () => import('../views/reports-view/reports-view').then((m) => m.ReportsView) },
```

## Vrstni red implementacije (glej tasks.md)

1. Backend: `ReportRules` + testi.
2. Backend: `ReportService`, `ReportPdfDocument`, registracija v DI.
3. Backend: endpoint v `InstallationsController`.
4. Frontend: `ReportService` (Angular), `reports-view`, routing.
5. Lint + testi (frontend in backend) pred PR.
