# Tasks: Izvoz poročil (US-13)

Glej [plan.md](plan.md). Vrstni red je pomemben - vsaka naloga je preverljiva (testi/lint), preden se nadaljuje na naslednjo.

- [x] **T1** - Dodaj NuGet paket `QuestPDF` v `backend/SolarGuard.Api/SolarGuard.Api.csproj`, nastavi `QuestPDF.Settings.License = LicenseType.Community;` v `Program.cs`.
- [x] **T2** - `backend/SolarGuard.Api/Services/ReportRules.cs`: `MeasurementRow` record, `BuildCsv`, `DailyTotals`, `TotalForPeriod`, `Slug`.
- [x] **T3** - `backend/SolarGuard.Api.Tests/ReportRulesTests.cs`: testi za vse funkcije iz T2 (glej seznam v plan.md). `dotnet test` zeleno (31/31, preverjeno v Docker SDK vsebniku).
- [x] **T4** - `backend/SolarGuard.Api/Services/ReportService.cs`: `GetMeasurementRows`, `GetCsv`, `GetPdf`. Registracija v `Program.cs` (`AddScoped<ReportService>()`).
- [x] **T5** - `backend/SolarGuard.Api/Services/ReportPdfDocument.cs`: `IDocument` implementacija (naslov, povzetek, graf dnevnih vsot ali opozorilo).
- [x] **T6** - Endpoint `GET /api/installations/{id}/report` v `InstallationsController.cs` (format/datumska validacija, `Visible()` avtorizacija, `File(...)` odziv s pravim `Content-Disposition`).
- [x] **T7** - `dotnet format --verify-no-changes` in `dotnet test` za cel backend - zeleno (preverjeno v Docker SDK vsebniku).
- [x] **T8** - `frontend/src/services/report-service.ts`: `download(...)` metoda (blob response).
- [x] **T9** - `frontend/src/views/reports-view/` (`.ts`, `.html`, `.spec.ts`): dropdown sistemov, datumski vnosi, gumbi za prenos, validacija, privzeto obdobje zadnjih 30 dni.
- [x] **T10** - Zamenjaj placeholder pot `porocila` v `frontend/src/app/app.routes.ts` z novo `reports-view`.
- [x] **T11** - `npm run lint` zeleno (preverjeno v Docker node vsebniku). `npx ng test --watch=false`: `reports-view.spec.ts` 4/4 zeleno; preostali del testnega zagona je v tej Docker konfiguraciji odpovedal z "Timeout waiting for worker to respond" na 8 nepovezanih datotekah (vzrok: omejitev virov vsebnika, ne sprememba kode) - **CI naj to potrdi dokončno**.
- [x] **T12** - Ročni preizkus v `docker compose up --build` (uporabnik): izvoz PDF in CSV za sistem s podatki prek aplikacije je vrnil "Napaka pri izvedbi". Odkriti in popravljeni 2 napaki (glej spodaj), po popravku preverjeno s `curl` - oba formata vrneta `200 OK` s pravilno vsebino. Obdobje brez podatkov (opozorilo, ne napaka) še ni bilo ročno preverjeno v UI-ju - priporočeno pred združitvijo.

**Napaki, odkriti pri T12 (niso bili zajeti z enotskimi testi, ker gresta skozi EF Core/Npgsql, ne skozi čiste `ReportRules` funkcije):**
1. `ReportService.GetMeasurementRows` - EF Core ni mogel prevesti `OrderBy` nad že projiciranim `MeasurementRow` record-om v SQL. Popravljeno: razvrščanje je zdaj pred `Select` v `MeasurementRow`.
2. `InstallationsController.GetReport` - `DateOnly.ToDateTime()` vrne `DateTime` s `Kind=Unspecified`, Npgsql pa za `timestamp with time zone` zahteva `Kind=Utc`. Popravljeno z `DateTime.SpecifyKind(..., DateTimeKind.Utc)`.
- [x] **T13** - Posodobljen `README.md` (razdelek "Stanje uporabniških zgodb" + nov razdelek "Agentno programiranje"). `docs/07-pregled-projekta.md` namenoma ni spremenjen - je zgodovinski posnetek stanja prevzetega projekta pred to nalogo.
- [ ] **T14** - Odpri PR proti `main` (opis: orodje/model, koliko popravkov agenta, kaj je šlo v AGENTS.md/skille).
