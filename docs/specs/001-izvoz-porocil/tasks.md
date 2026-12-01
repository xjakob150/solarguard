# Tasks: Izvoz poročil (US-13)

Glej [plan.md](plan.md). Vrstni red je pomemben - vsaka naloga je preverljiva (testi/lint), preden se nadaljuje na naslednjo.

- [ ] **T1** - Dodaj NuGet paket `QuestPDF` v `backend/SolarGuard.Api/SolarGuard.Api.csproj`, nastavi `QuestPDF.Settings.License = LicenseType.Community;` v `Program.cs`.
- [ ] **T2** - `backend/SolarGuard.Api/Services/ReportRules.cs`: `MeasurementRow` record, `BuildCsv`, `DailyTotals`, `TotalForPeriod`, `Slug`.
- [ ] **T3** - `backend/SolarGuard.Api.Tests/ReportRulesTests.cs`: testi za vse funkcije iz T2 (glej seznam v plan.md). `dotnet test` zeleno.
- [ ] **T4** - `backend/SolarGuard.Api/Services/ReportService.cs`: `GetMeasurementRows`, `GetCsv`, `GetPdf`. Registracija v `Program.cs` (`AddScoped<ReportService>()`).
- [ ] **T5** - `backend/SolarGuard.Api/Services/ReportPdfDocument.cs`: `IDocument` implementacija (naslov, povzetek, graf dnevnih vsot ali opozorilo).
- [ ] **T6** - Endpoint `GET /api/installations/{id}/report` v `InstallationsController.cs` (format/datumska validacija, `Visible()` avtorizacija, `File(...)` odziv s pravim `Content-Disposition`).
- [ ] **T7** - `dotnet format --verify-no-changes` in `dotnet test` za cel backend - zeleno pred nadaljevanjem na frontend.
- [ ] **T8** - `frontend/src/services/report-service.ts`: `download(...)` metoda (blob response).
- [ ] **T9** - `frontend/src/views/reports-view/` (`.ts`, `.html`, `.spec.ts`): dropdown sistemov, datumski vnosi, gumbi za prenos, validacija, privzeto obdobje zadnjih 30 dni.
- [ ] **T10** - Zamenjaj placeholder pot `porocila` v `frontend/src/app/app.routes.ts` z novo `reports-view`.
- [ ] **T11** - `npm run lint` in `npx ng test --watch=false` v `frontend/` - zeleno.
- [ ] **T12** - Ročni preizkus v `docker compose up --build`: izvoz PDF in CSV za sistem z podatki, in za obdobje brez podatkov (opozorilo, ne napaka).
- [ ] **T13** - Posodobi `README.md` (razdelek "Stanje uporabniških zgodb" - US-13 iz "neobvezna, še ni narejena" v "implementirana") in `docs/07-pregled-projekta.md`, če je potrebno.
- [ ] **T14** - Odpri PR proti `main` (opis: orodje/model, koliko popravkov agenta, kaj je šlo v AGENTS.md/skille).
