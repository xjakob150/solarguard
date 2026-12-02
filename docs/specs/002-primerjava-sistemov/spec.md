# Spec: Primerjava z drugimi sistemi - benchmarking (US-14)

Vir: [docs/05-uporabniske-zgodbe.md](../../05-uporabniske-zgodbe.md) US-14.

## Zahteva

Kot lastnik sistema želim primerjati učinkovitost svojega sistema s podobnimi sistemi (podobna nazivna moč, bližina), da lahko ocenim, ali moja elektrarna dosega pričakovano povprečje.

## Obseg

### API

Nov endpoint: `GET /api/installations/{id}/benchmark?period=dan|teden|mesec|leto` (privzeto `mesec`; ista 4 obdobja kot pri `/production`).

- Avtorizacija: enaka kot `/savings` (`Visible()`, serviser nima dostopa - `Forbid()`).
- Primerljiv sistem: nazivna moč v razponu ±20 % uporabnikove, oddaljenost ≤ 20 km (haversine razdalja po `Latitude`/`Longitude`), različen od uporabnikovega sistema.
- Primerjava: proizvodnja na kW nazivne moči (kWh/kW) za izbrano obdobje - uporabnikova vrednost proti povprečju primerljive skupine.
- Odgovor: `{ period, ownKwhPerKw, groupAvgKwhPerKw, comparableCount, warning }` - `groupAvgKwhPerKw` je `null`, če je `comparableCount < 3` (nezadostni podatki), takrat je `warning` izpolnjen z razlago. Enako, če sistem nima nastavljene lokacije (`Latitude`/`Longitude` = 0).
- Anonimizirano: odgovor ne vsebuje podatkov o posameznih drugih sistemih, samo agregat.

### Frontend

Nova komponenta `benchmark-card` na `system-detail-view` (poleg `savings-card`/`forecast-card`), vidna lastniku in adminu:
- izbira obdobja (dan/teden/mesec/leto, enako kot `ProductionService.Periods`),
- prikaz: "Tvoj sistem: X kWh/kW" in "Povprečje podobnih sistemov (N): Y kWh/kW", z razliko v odstotkih,
- če `warning` ni `null`, prikaže opozorilo namesto primerjave (ne napako).

## Sprejemni kriteriji (iz US-14, nespremenjeni)

- Primerjava uporablja sisteme podobne nazivne moči (± 20 %) v radiju 20 km od lokacije uporabnikovega sistema.
- Prikazana je povprečna proizvodnja na kW nazivne moči primerjalne skupine in uporabnikova vrednost za isto obdobje.
- Primerjava je anonimizirana - prikazano je samo povprečje skupine, ne podatkov posameznih drugih uporabnikov.
- Če v radiju ni dovolj primerljivih sistemov (manj kot 3), se prikaže opozorilo o nezadostnih podatkih.

## Izven obsega

- Prikaz lokacij drugih sistemov na zemljevidu ali kakršno koli razkritje njihove identitete.
- Zgodovinski trend primerjave skozi čas (samo trenutno obdobje).
