# Tasks: Primerjava z drugimi sistemi (US-14)

Glej [plan.md](plan.md).

- [ ] **T1** - `backend/SolarGuard.Api/Services/BenchmarkRules.cs`: `InstallationLocation`, `DistanceKm`, `FindComparable`, `Compare`.
- [ ] **T2** - `backend/SolarGuard.Api.Tests/BenchmarkRulesTests.cs`: testi iz plan.md.
- [ ] **T3** - `ProductionService.Window(period, now)` - javna metoda, brez podvajanja obstoječe logike obdobij.
- [ ] **T4** - `Models/BenchmarkResult.cs` (ali ob kontrolerju) + `BenchmarkService.cs`, registracija v `Program.cs`.
- [ ] **T5** - Endpoint `GET /api/installations/{id}/benchmark` v `InstallationsController.cs`.
- [ ] **T6** - `dotnet format --verify-no-changes` in `dotnet test` - zeleno.
- [ ] **T7** - `frontend/src/services/dtos/benchmark.ts`, `frontend/src/services/benchmark-service.ts`.
- [ ] **T8** - `frontend/src/components/benchmark-card/` (`.ts`/`.html`/`.spec.ts`).
- [ ] **T9** - Vključi `BenchmarkCard` v `system-detail-view.ts`/`.html`.
- [ ] **T10** - `npm run lint` in `npx ng test --watch=false` - zeleno.
- [ ] **T11** - Ročni preizkus v `docker compose up --build` (realen sistem z lokacijo in brez primerljivih sistemov) - **pred** odpiranjem PR-ja, ne po merge-u (nauk iz US-13).
- [ ] **T12** - Posodobi `README.md` ("Stanje uporabniških zgodb" - US-14 implementirana).
- [ ] **T13** - Odpri PR proti `main` (opis: orodje/model, popravki, kaj je šlo v AGENTS.md/skille).
