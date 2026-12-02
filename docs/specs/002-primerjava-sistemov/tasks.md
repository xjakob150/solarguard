# Tasks: Primerjava z drugimi sistemi (US-14)

Glej [plan.md](plan.md).

- [x] **T1** - `backend/SolarGuard.Api/Services/BenchmarkRules.cs`: `InstallationLocation`, `DistanceKm`, `FindComparable`, `Compare`.
- [x] **T2** - `backend/SolarGuard.Api.Tests/BenchmarkRulesTests.cs`: testi iz plan.md (7 testov).
- [x] **T3** - `ProductionService.Window(period, now)` - javna metoda, brez podvajanja obstoječe logike obdobij.
- [x] **T4** - `Models/BenchmarkResult.cs` + `BenchmarkService.cs`, registracija v `Program.cs`.
- [x] **T5** - Endpoint `GET /api/installations/{id}/benchmark` v `InstallationsController.cs`.
- [x] **T6** - `dotnet format --verify-no-changes` in `dotnet test` (41/41) - zeleno (prvič, brez popravkov).
- [x] **T7** - `frontend/src/services/dtos/benchmark.ts`, `frontend/src/services/benchmark-service.ts`.
- [x] **T8** - `frontend/src/components/benchmark-card/` (`.ts`/`.html`/`.spec.ts`), nov zavihek "Primerjava" v `shared/constants/system-tabs.ts` (samo za lastnika/admina, ne za serviserja).
- [x] **T9** - Vključeno `BenchmarkCard` v `system-detail-view.ts`/`.html`.
- [x] **T10** - `npm run lint` zeleno; `benchmark-card.spec.ts` (4/4) zeleno.
- [x] **T11** - Ročni preizkus v `docker compose up --build` **pred** PR-jem - preverjeno prek `curl` za vsa 4 obdobja in neveljaven format (`400`), brez izjem v dnevniku. Seed podatki imajo samo 2 sistema (daleč narazen), zato je `warning` pričakovano prikazan - robni primer "dovolj primerljivih sistemov" ni bil preverjen v živo (ni primernih testnih podatkov), a je pokrit z enotskimi testi `BenchmarkRulesTests`.
- [x] **T12** - Posodobljen `README.md` ("Stanje uporabniških zgodb" - US-14 implementirana).
- [ ] **T13** - Odpri PR proti `main` (opis: orodje/model, popravki, kaj je šlo v AGENTS.md/skille).
