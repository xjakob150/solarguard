# AGENTS.md

Navodila za agentno programiranje v repozitoriju Solar Guard. Glej tudi [README.md](README.md) (tehnologije, lokalni zagon) in [docs/](docs/) (zasnova, podatkovni model, uporabniške zgodbe, ADR-ji).

## Namestitev in zagon

```
docker compose up --build        # celotna app: frontend :4200, API :8080, Postgres, Mailpit :8025
```

Brez Dockerja (glej README za podrobnosti o okoljskih spremenljivkah):

```
cd backend/SolarGuard.Api && dotnet run
cd frontend && npm install && npm start
```

## Lint

```
cd frontend && npm run lint       # ESLint (ng lint)
cd backend && dotnet format --verify-no-changes
```

`dotnet format` brez `--verify-no-changes` popravi datoteke na mestu - uporabi to, če lint pade.

## Testi

```
cd frontend && npx ng test --watch=false
cd backend && dotnet test SolarGuard.Api.Tests/SolarGuard.Api.Tests.csproj
```

**Pravilo:** pred vsako oddano spremembo (commit/PR) poženi lint in teste za vse dele kode, ki jih je sprememba dotaknila (frontend in/ali backend). CI (`.github/workflows/ci-cd.yml`) ju požene znova na vsakem PR-ju proti `main` - PR ne more biti združen, če `Lint`, `Build` ali `Test` ne uspejo.

**Pravilo:** za nov/spremenjen endpoint, ki dodaja EF Core poizvedbo (nov `*Service.cs`), poleg `dotnet test` ročno preizkusi klic prek `docker compose up --build` (ali vsaj preveri dnevnik vsebnika), **preden** odpreš PR oz. preden je PR združen. Enotski testi `*Rules.cs` so čiste funkcije in ne gredo skozi EF Core/Npgsql, zato ne zajamejo napak kot "LINQ expression could not be translated" (npr. `OrderBy` nad že projiciranim record-om - razvrsti pred `Select`) ali "Cannot write DateTime with Kind=Unspecified" (Npgsql za `timestamp with time zone` zahteva `DateTimeKind.Utc`, `DateOnly.ToDateTime()` pa vrne `Unspecified` - uporabi `DateTime.SpecifyKind(..., DateTimeKind.Utc)`).

## Struktura projekta

| Kje | Kaj |
|---|---|
| `backend/SolarGuard.Api/Controllers/` | REST končne točke, eden po viru (npr. `AlarmsController`) |
| `backend/SolarGuard.Api/Services/` | poslovna logika; vzorec `<Ime>Rules.cs` (čiste, enotsko testirane funkcije) + `<Ime>Service.cs` (orkestracija, DB/zunanji klici) |
| `backend/SolarGuard.Api/Models/` | EF Core entitete |
| `backend/SolarGuard.Api/Migrations/` | EF Core migracije (glej spodaj - ne urejaj ročno) |
| `backend/SolarGuard.Api.Tests/` | enotski testi `*Rules.cs` datotek |
| `frontend/src/views/` | strani (ena po poti, npr. `dashboard-view`) |
| `frontend/src/components/` | ponovno uporabne komponente |
| `frontend/src/services/` | HTTP klienti do API-ja, `dtos/` za tipe odzivov |
| `frontend/src/shared/` | guards, interceptorji, konstante, skupni modeli/utili |
| `docs/0N-*.md` | zasnova, podatkovni model, arhitektura, uporabniške zgodbe (US-01...US-15), wireframes |
| `docs/adr/` | arhitekturne odločitve (ADR) - preberi pred spremembami, ki vplivajo na izbiro tehnologije ali arhitekturni vzorec |
| `mcp-server/` | lasten MCP strežnik (TypeScript) - kliče backend API, da ga lahko agent uporablja; `npm install && npm run build` v tej mapi pred uporabo |
| `docs/specs/` | specifikacije funkcionalnosti po specifikacijskem toku (spec.md/plan.md/tasks.md) |
| `soa/device-service/` | ločen servis za simulacijo/registracijo naprav |

Preberi relevantno uporabniško zgodbo v `docs/05-uporabniske-zgodbe.md` preden implementiraš ali spreminjaš funkcionalnost, ki jo pokriva - acceptance criteria tam so merilo za "narejeno". Preberi ADR v `docs/adr/` preden predlagaš drugačno tehnologijo ali vzorec, kot je tam že odločen.

## Konvencije

- Backend: C#, 4-presledčni zamik, `PascalCase` za razrede/metode, poslovna logika brez stranskih učinkov gre v `*Rules.cs` (lažje enotsko testiranje), ne v `*Service.cs` ali kontrolerje.
- Frontend: Angular standalone komponente, signali (ne `NgModule`, ne RxJS stanje kjer zadošča signal), TypeScript strict, enojni narekovaji (`.prettierrc`), 2-presledčni zamik.
- Imena datotek/map po obstoječem vzorcu (`kebab-case` za Angular, `PascalCase.cs` za backend).
- Nove REST poti sledijo vzorcu obstoječih kontrolerjev (DTO v `Services/dtos` ali `Models`, avtorizacija prek vlog kot v `AuthController`/`[Authorize]`).

## Omejitve - brez izrecne potrditve uporabnika agent NE sme:

- urejati `.github/workflows/*` (CI/CD cevovod),
- urejati ali brisati obstoječih EF Core migracij v `backend/SolarGuard.Api/Migrations/` (nova funkcionalnost dobi novo migracijo z `dotnet ef migrations add`, obstoječih se ne spreminja),
- urejati `.env`, `appsettings*.json` s produkcijskimi skrivnostmi, ali kateri koli zapis z API ključi/gesli,
- poganjati `git push --force`, `git reset --hard`, `docker compose down -v` (pobriše podatke baze) ali drugih uničujočih ukazov,
- spreminjati `docker-compose.pi.yml` (produkcijska konfiguracija za Raspberry Pi).

## Varnost

Agent ne sme brati ali izpisovati vsebine `.env` datotek ali drugih skrivnosti. MCP in drugi zunanji dostopi uporabljajo okoljske spremenljivke/varno avtentikacijo, nikoli vpisane žetone v konfiguracijskih datotekah (glej `.mcp.json`).
