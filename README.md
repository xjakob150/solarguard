# Solar Guard

[![CI/CD](https://github.com/xjakob150/solarguard/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/xjakob150/solarguard/actions/workflows/ci-cd.yml)

Platforma za nadzor proizvodnje sončnih elektrarn v gospodinjstvih. Primerja dejansko proizvodnjo s pričakovano (glede na lokacijo, sezono in vreme), zazna odstopanja (okvara, umazanija, senca) in samodejno ustvari alarm ter servisni nalog. Uporabniki so lastniki sistemov, serviserji in administratorji.

Nameščena aplikacija: **https://solarguard-1.onrender.com** (backend API: https://solarguard-jaa0.onrender.com/swagger)

## Tehnologije

- Frontend: Angular (standalone komponente, signali), TypeScript, testi z vitest
- Backend: ASP.NET Core Web API (C#, .NET 10), Entity Framework Core
- Podatkovna baza: PostgreSQL (na Raspberry Pi CockroachDB)
- Avtentikacija: ASP.NET Core Identity + JWT
- Vreme: Open-Meteo (sevanje in oblačnost za pričakovano proizvodnjo in napoved)
- E-pošta: SMTP prek MailKit, lokalno Mailpit
- Lokalni razvoj: Docker, Docker Compose

## CI/CD

Ob vsakem pull requestu in pushu na `main` se sproži `.github/workflows/ci-cd.yml`:

1. **Lint** – preveri slog kode: ESLint za frontend (`ng lint`), `dotnet format --verify-no-changes` za backend.
2. **Build** – zgradi backend (`dotnet publish`) in frontend (`ng build`), pri čemer se v `environment.ts` vgradi URL backenda iz repo spremenljivke `API_URL`, da frontend kliče backend prek absolutnega naslova (`apiUrlInterceptor`). Odvisnosti so predpomnjene (npm, NuGet), rezultat se naloži kot artefakt.
3. **Test** – požene teste frontenda (`ng test`, 85 testov) in backenda (`dotnet test`, 22 testov poslovne logike), poročilo o pokritosti kode se naloži kot artefakt.
4. **Deploy** – samo ob pushu na `main` in samo, če so prejšnji trije jobi uspešni: sproži namestitev na Render (backend kot Web Service, frontend kot Static Site).

Veja `main` je zaščitena – `Lint`, `Build` in `Test` morajo uspeti, preden je pull request mogoče združiti.

## Lokalni zagon

Potrebuješ samo Docker (Docker Desktop mora teči).

```
git clone git@github.com:HribernikBlaz/solarguard.git
cd solarguard
docker compose up --build
```

Ob prvem zagonu se samodejno ustvari baza (shema iz `backend/SolarGuard.Api/Migrations/init.sql`) in napolni s testnimi podatki (`backend/seed.sql`: 2 sistema, 4 naprave, meritve zadnjih 8 dni).

| Kaj               | Naslov                                                                    |
| ----------------- | ------------------------------------------------------------------------- |
| Aplikacija        | http://localhost:4200                                                     |
| API (Swagger)     | http://localhost:8080/swagger                                             |
| Mailpit (e-pošta) | http://localhost:8025                                                     |
| Baza (PostgreSQL) | localhost:5432, baza `solarguard`, uporabnik `postgres`, geslo `postgres` |

Prijava:

| Vloga | E-pošta | Geslo |
|---|---|---|
| Lastnik (ima testne sisteme) | `lastnik@solarguard.local` | `Lastnik12345` |
| Admin (vidi vse) | `admin@solarguard.local` | `Admin12345` |

Nov lastnik se ustvari z registracijo v aplikaciji in na začetku nima sistemov.

**Serviser** v testnih podatkih ne obstaja, ker se ne more registrirati sam. Ustvari ga admin prek API-ja:

1. V PowerShellu se prijavi kot admin in ustvari serviserja:

```
$token = (Invoke-RestMethod -Method Post http://localhost:8080/api/auth/login -ContentType 'application/json' -Body '{"email":"admin@solarguard.local","password":"Admin12345"}').token
Invoke-RestMethod -Method Post http://localhost:8080/api/auth/users -Headers @{Authorization="Bearer $token"} -ContentType 'application/json' -Body '{"email":"serviser@solarguard.local","password":"Serviser12345","firstName":"Sara","lastName":"Serviser","role":"Serviser"}'
```

2. V aplikaciji kot admin odpri **Sistemi**, uredi sistem in izberi serviserja. Serviser nato vidi ta sistem (samo za branje), njegove naprave in svoje servisne naloge.

### Strani po vlogah

| Stran | Lastnik | Serviser | Admin |
|---|---|---|---|
| Dashboard (graf, primerjava s pričakovano, prihranek, alarmi) | da | ne | da |
| Pregled platforme | ne | ne | da |
| Zemljevid, Toplotna karta, Napoved | da | ne | da |
| Moji sistemi / Sistemi, Naprave | da (svoji) | samo branje (dodeljeni) | da (vsi) |
| Alarmi | da | ne | da |
| Servisni nalogi | da (svojih sistemov) | da (dodeljeni njemu) | da |
| Obvestila | da | da | da |
| Nastavitve (obveščanje) | da | ne | da |
| Meritve | ne | ne | da |

### Stanje uporabniških zgodb

Vse uporabniške zgodbe US-01 do US-15 so implementirane (opis in kriteriji v [docs/05-uporabniske-zgodbe.md](docs/05-uporabniske-zgodbe.md)).

US-13 (izvoz poročil, stran **Poročila**) in US-14 (primerjava z drugimi sistemi, zavihek **Primerjava** na strani sistema) sta bili razviti po specifikacijskem toku z agentom - glej [docs/specs/001-izvoz-porocil/](docs/specs/001-izvoz-porocil/) in [docs/specs/002-primerjava-sistemov/](docs/specs/002-primerjava-sistemov/).

Alarmi se zaznavajo vsako uro. Ob zagonu API-ja se zaznavanje, preverjanje garancij in mejnikov izvede takoj, zato po `docker compose restart solarguard-api` rezultat vidiš v pol minute.

### E-poštna obvestila

Lokalno e-pošto sprejme Mailpit (del `docker compose`), ki je ne pošlje naprej. Poslana sporočila so v spletnem vmesniku http://localhost:8025, obvestila pa tudi v aplikaciji na strani Obvestila (stolpec E-pošta pokaže, ali je bila poslana).

Za pravo dostavo v `.env` (ni v repozitoriju) dodaj nastavitve SMTP strežnika, na primer za Gmail z geslom za aplikacije:

```
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=ime@gmail.com
SMTP_PASSWORD=geslo-za-aplikacije
SMTP_FROM=ime@gmail.com
```

Nato `docker compose up -d`. Sporočila gredo na e-poštni naslov uporabnika, zato testni računi `@solarguard.local` pravih sporočil ne dobijo; za preizkus se registriraj s pravim naslovom. Če SMTP ni nastavljen (privzeto na Raspberry Pi), obvestila ostanejo samo v aplikaciji in so označena kot nedostavljena.

Ponastavitev baze (nov seed, pobriše tudi registrirane uporabnike): `docker compose down -v`, nato ponovno `docker compose up --build`.

### Testi

```
cd frontend
npx ng test --watch=false
```

Backend: enotski testi pravil poslovne logike (`backend/SolarGuard.Api/Services/*Rules.cs`) so v `backend/SolarGuard.Api.Tests`.

```
cd backend
dotnet test SolarGuard.Api.Tests/SolarGuard.Api.Tests.csproj
```

### Razvoj brez Dockerja za API in splet

V treh terminalih (v PowerShellu):

```
docker compose up solarguard-db

cd backend/SolarGuard.Api
$env:ASPNETCORE_ENVIRONMENT = "Development"; $env:ASPNETCORE_URLS = "http://localhost:8080"; dotnet run

cd frontend
npm install; npm start
```

Razvojne nastavitve (povezava na lokalno bazo in JWT ključ) so v `appsettings.json` in `appsettings.Development.json`. Če želiš admina, pred `dotnet run` nastavi še `$env:Admin__Email` in `$env:Admin__Password`. Frontend (`npm start`) in celoten `docker compose up` oba uporabljata port 4200, zato ju ne poganjaj hkrati.

## Raspberry Pi

Produkcijska različica je v `docker-compose.pi.yml` (baza CockroachDB je zunaj repozitorija, spletna stran prek Cloudflare tunela). V `.env` morajo biti `TUNNEL_TOKEN`, `JWT_KEY` ter neobvezno `ADMIN_EMAIL`, `ADMIN_PASSWORD` in nastavitve SMTP (`SMTP_HOST`, `SMTP_PORT`, `SMTP_USER`, `SMTP_PASSWORD`, `SMTP_FROM`) za pošiljanje obvestil.

```
docker compose -f docker-compose.pi.yml up -d --build
```

Če baza že obstaja, se za nove tabele požene samo razlika: `dotnet ef migrations script <prejšnja migracija> <nova migracija>`.

## Agentno programiranje

Projekt je pripravljen za delo s kodirnim agentom **Claude Code**. Zaženeš ga v korenu repozitorija (`claude` v terminalu ali razširitev za VS Code) - agent samodejno prebere `CLAUDE.md` → `AGENTS.md` in od tam navodila za zagon, lint, teste ter omejitve.

Pregled datotek za agenta:

| Datoteka/mapa | Namen |
|---|---|
| [AGENTS.md](AGENTS.md) | glavna navodila: ukazi, struktura projekta, konvencije, omejitve |
| [CLAUDE.md](CLAUDE.md) | `@AGENTS.md` - preusmeritev za Claude Code |
| [.claude/skills/](.claude/skills/) | ponovljivi postopki: `add-api-endpoint`, `add-adr`, `add-angular-view` |
| [.claude/settings.json](.claude/settings.json) | varnostne omejitve (brez `.env`, migracij, CI workflows, `rm -rf`, force push ...) in hook za samodejni formatter/linter po vsaki spremembi |
| [.mcp.json](.mcp.json) | konfiguracija MCP strežnikov: GitHub (žeton prek okoljske spremenljivke) in `solarguard` (lasten strežnik, glej spodaj) |
| [mcp-server/](mcp-server/) | lasten MCP strežnik, ki agentu omogoči uporabo SolarGuard API-ja (branje/pisanje sistemov) - podrobnosti in primer uporabe v [mcp-server/README.md](mcp-server/README.md) |
| [docs/adr/](docs/adr/) | arhitekturne odločitve |
| [docs/specs/](docs/specs/) | specifikacije funkcionalnosti po toku spec → plan → tasks (npr. [001-izvoz-porocil](docs/specs/001-izvoz-porocil/) za US-13) |

## Dokumentacija

- [01 Zasnova rešitve](docs/01-zasnova-resitve.md)
- [02 Funkcionalnosti in obseg](docs/02-funkcionalnosti-in-obseg.md)
- [03 Podatkovni model](docs/03-podatkovni-model.md)
- [04 Arhitektura in tehnološki sklad](docs/04-arhitektura-in-tehnoloski-sklad.md)
- [05 Uporabniške zgodbe](docs/05-uporabniske-zgodbe.md)
- [06 Wireframes](docs/06-wireframes.md)
- [07 Pregled projekta](docs/07-pregled-projekta.md)
- [Arhitekturne odločitve (ADR)](docs/adr/)
