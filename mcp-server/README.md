# SolarGuard MCP strežnik

MCP strežnik (TypeScript, [uradni SDK](https://github.com/modelcontextprotocol/typescript-sdk)), ki kodirnemu agentu omogoči, da **uporablja** SolarGuard aplikacijo - ne le pisanje kode zanjo. Kliče obstoječi REST API backenda (`backend/SolarGuard.Api`) prek HTTP, z lastnim uporabniškim računom.

## Zagon

### 1. Namenski uporabniški račun

Strežnik se prijavlja kot ločen uporabnik (ne kot pravi lastnik/admin). Ustvari ga obstoječi admin prek API-ja (enako kot ustvarjanje serviserja v glavnem [README.md](../README.md)):

```powershell
$token = (Invoke-RestMethod -Method Post http://localhost:8080/api/auth/login -ContentType 'application/json' -Body '{"email":"admin@solarguard.local","password":"Admin12345"}').token
Invoke-RestMethod -Method Post http://localhost:8080/api/auth/users -Headers @{Authorization="Bearer $token"} -ContentType 'application/json' -Body '{"email":"agent@solarguard.local","password":"<mocno-geslo>","firstName":"MCP","lastName":"Agent","role":"Admin"}'
```

Vloga `Admin`, da orodja vidijo/urejajo vse sisteme, ne samo tiste, ki jih ustvari sam.

### 2. Okoljske spremenljivke

```
cp .env.example .env
```

in vnesi `SOLARGUARD_AGENT_PASSWORD` (geslo iz koraka 1). `.env` ni v repozitoriju (`.gitignore`).

| Spremenljivka | Privzeto | Pomen |
|---|---|---|
| `SOLARGUARD_API_URL` | `http://localhost:8080` | Naslov backend API-ja |
| `SOLARGUARD_AGENT_EMAIL` | - | E-poštni naslov namenskega računa |
| `SOLARGUARD_AGENT_PASSWORD` | - | Geslo namenskega računa |

### 3. Gradnja in zagon

```
npm install
npm run build
npm start
```

Strežnik komunicira prek stdio (MCP standard) - normalno ga ne poganjaš ročno, kliče ga kodirni agent prek konfiguracije v `.mcp.json` (glej spodaj).

## Konfiguracija v agentu (`.mcp.json`)

V korenu repozitorija:

```json
"solarguard": {
  "command": "node",
  "args": ["mcp-server/dist/index.js"],
  "env": {
    "SOLARGUARD_API_URL": "${SOLARGUARD_API_URL}",
    "SOLARGUARD_AGENT_EMAIL": "${SOLARGUARD_AGENT_EMAIL}",
    "SOLARGUARD_AGENT_PASSWORD": "${SOLARGUARD_AGENT_PASSWORD}"
  }
}
```

`${VAR}` se razreši iz okoljskih spremenljivk seje agenta (ne iz `.env` datoteke te mape) - torej jih je treba nastaviti tudi tam (npr. `setx SOLARGUARD_AGENT_PASSWORD "..."` v PowerShellu), enako kot za GitHub MCP v glavnem README-ju. `npm run build` je treba pognati vsaj enkrat, da obstaja `dist/index.js`.

## Orodja (tools)

| Orodje | Branje/Pisanje | Opis |
|---|---|---|
| `list_installations` | branje | Seznam vseh sistemov (ime, naslov, lokacija, nazivna moč, cena elektrike). `GET /api/installations`. |
| `get_production_summary` | branje | Primerjava dejanske/pričakovane proizvodnje in finančni prihranek za sistem in obdobje (`dan`/`teden`/`mesec`/`leto`). `GET /api/installations/{id}/production` + `/savings`. |
| `create_installation` | **pisanje** | Registrira nov sistem. `POST /api/installations`. Validacija: ime/naslov dolžina, lat/lon v veljavnem razponu, nazivna moč in cena pozitivni in v smiselnih mejah. |
| `update_installation_price` | **pisanje** | Posodobi ceno elektrike obstoječega sistema (vpliva na izračun prihranka za naprej). `GET` + `PUT /api/installations/{id}`. Validacija: cena med 0 in 10 €/kWh. |

Vsako orodje ima v MCP-ju opisano shemo argumentov (Zod), ki jo odjemalec (agent) vidi in uporabi za validacijo še pred klicem - napačen tip ali vrednost zunaj dovoljenega razpona vrne jasno napako brez klica API-ja.

## Vir (resource)

`solarguard://docs/data-model` - vsebina [docs/03-podatkovni-model.md](../docs/03-podatkovni-model.md) (entitete Uporabnik/Sistem/Naprava/Meritev/Alarm/ServisniNalog in njihove povezave). Agent ga lahko prebere za kontekst pred sklepanjem o podatkih iz orodij zgoraj.

## Primer uporabe z agentom

Primer poizvedbe, ki zahteva vsaj dva klica orodij:

> "Za sistem Hiša Novak preveri proizvodnjo v tem mesecu in, če je cena elektrike napačna, jo popravi na 0,19 €/kWh."

Agent tipično pokliče:
1. `list_installations` - najde `installationId` za "Hiša Novak".
2. `get_production_summary` - prebere proizvodnjo/prihranek za ta sistem.
3. `update_installation_price` - če je treba, popravi ceno (zapis).

Dejansko preverjeno (brez UI, prek MCP protokola neposredno): `list_installations` je vrnil pravo bazo sistemov, `get_production_summary` pravo primerjavo proizvodnje, `update_installation_price` je uspešno spremenil ceno v bazi, `create_installation` je ustvaril nov zapis, in Zod validacija je pravilno zavrnila neveljaven vnos (negativna cena) še preden je prišlo do klica API-ja.
