# Spec: Izvoz poročil o proizvodnji in prihranku (US-13)

Vir: [docs/05-uporabniske-zgodbe.md](../../05-uporabniske-zgodbe.md) US-13. Odločitev o PDF knjižnici: [docs/adr/0005-questpdf-za-izvoz-porocil.md](../../adr/0005-questpdf-za-izvoz-porocil.md).

## Zahteva

Kot lastnik sistema (ali admin za kateri koli sistem) želim izvoziti poročilo o proizvodnji in prihranku za izbrano časovno obdobje, v formatu PDF ali CSV, da ga lahko shranim ali delim.

## Obseg

### API

En endpoint: `GET /api/installations/{id}/report?from={date}&to={date}&format=pdf|csv`

- `{id}` - ID sistema (`Installation`). Avtorizacija enaka kot pri drugih `OwnedController`-jih: lastnik lahko izvozi samo svoje sisteme, admin vse. Dostop brez ustreznih pravic vrne `403`/`404` (kot obstoječi vzorec).
- `from`, `to` - datuma (brez časa), `to` vključno do konca dneva.
- `format` - `pdf` ali `csv`; brez ali z neveljavno vrednostjo vrne `400`.
- Odgovor: `FileContentResult`, `Content-Type` `application/pdf` ali `text/csv`, `Content-Disposition: attachment; filename="porocilo_<slug-imena-sistema>_<from>_<to>.<ext>"`.

### CSV izvoz

- Ena vrstica na meritev na napravo (surovi podatki, brez agregacije).
- Stolpci: `Čas;Naprava;Proizvodnja (kWh);Temperatura (°C)` (glava v prvi vrstici).
  - `Čas`: `yyyy-MM-dd HH:mm`.
  - `Naprava`: serijska številka naprave (`Device.SerialNumber`).
  - Decimalke z vejico (`,`), ločilo stolpcev `;`.
- Kodiranje: UTF-8 z BOM (za pravilno odpiranje v slovenskem Excelu).
- Meritve urejene po času naraščajoče, nato po napravi.
- Obdobje brez meritev: CSV vsebuje samo glavo (0 podatkovnih vrstic), odziv je `200 OK` (ne napaka).

### PDF izvoz

Vsebina strani:
1. Naslov (ime sistema, obdobje).
2. Povzetek: skupna proizvodnja (kWh) in izračunan prihranek (EUR) za obdobje (uporabi obstoječo logiko iz `SavingsRules`/`ProductionRules`, omejeno na izbrano obdobje).
3. Graf proizvodnje: dnevne vsote proizvodnje (vsota vseh naprav po dnevih), preprost črtni/stolpčni graf narisan z QuestPDF primitivi (brez dodatne knjižnice za risanje).

Obdobje brez meritev: namesto grafa in s povzetkom "0 kWh / 0,00 EUR" se izpiše opozorilno besedilo "Za izbrano obdobje ni podatkov o proizvodnji.". Odziv je `200 OK` (ne napaka).

### Frontend

- Zamenjava obstoječega placeholder-ja na poti `porocila` (`frontend/src/app/app.routes.ts`) z novo stranjo `reports-view` (dostopna lastniku in adminu, enako kot zdaj: `canActivate: ownerOrAdmin`).
- Vsebina strani:
  - Dropdown izbire sistema (lastnikovi sistemi / vsi sistemi za admina - enak vzorec pridobivanja kot `forecast-view`/`InstallationService`).
  - Dva datumska vnosa (od/do), privzeto zadnjih 30 dni.
  - Dva gumba: "Prenesi PDF" in "Prenesi CSV" - kličeta API in sprožita prenos datoteke v brskalniku (ne nov zavihek).
  - Validacija: `od <= do`, obvezna izbira sistema; napake prikazane enako kot drugod (`errorText`).

## Sprejemni kriteriji (iz US-13, nespremenjeni)

- Uporabnik lahko izbere poljubno časovno obdobje (od-do datum) za izvoz.
- Poročilo je na voljo v formatu PDF in CSV.
- PDF poročilo vsebuje graf proizvodnje, skupno proizvodnjo (kWh) in izračunan prihranek (EUR) za izbrano obdobje.
- CSV izvoz vsebuje surove podatke meritev (časovni žig, proizvodnja, temperatura).
- Izvoz obdobja brez podatkov vrne prazno poročilo z opozorilom, ne napake.

## Izven obsega

- US-14 (primerjava z drugimi sistemi) - ločena zgodba.
- Pošiljanje poročila po e-pošti - ni zahtevano v US-13.
- Poljubno izbiranje stolpcev/formatiranja CSV-ja s strani uporabnika.
