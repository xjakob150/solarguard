# QuestPDF za generiranje PDF poročil

## Kontekst in problem

US-13 zahteva izvoz poročila o proizvodnji in prihranku v formatu PDF (z grafom proizvodnje) in CSV. Backend (`backend/SolarGuard.Api`) trenutno nima nobene knjižnice za generiranje PDF-ja ali risanje grafov. Katero knjižnico uporabiti za sestavljanje PDF-ja?

## Obravnavane možnosti

* QuestPDF (C#, fluent API, "Community" licenca)
* iText7 (AGPL ali plačljiva licenca)
* PdfSharp + MigraDoc (MIT, nižjenivojski API)

## Odločitev

Izbrana možnost: "QuestPDF", ker je njegova Community licenca brezplačna za ta projekt (osebni/študentski, nekomercialen), fluent API pa omogoča sestavljanje layouta (naslov, tabela povzetka, graf) brez dodatne knjižnice za risanje - enostaven črtni graf proizvodnje narišemo z QuestPDF-jevimi osnovnimi primitivi (črte, pravokotniki).

### Posledice

* Dobro, ker ni potrebna dodatna odvisnost za risanje grafa (QuestPDF primitivi zadoščajo za preprost črtni graf).
* Dobro, ker je C# fluent API hitro berljiv in se sklada z deklarativnim slogom preostale kode.
* Slabo, ker QuestPDF Community licenca omejuje uporabo pri podjetjih z letnim prihodkom nad 1 mio USD - za ta projekt ni relevantno, a bi bilo treba preveriti ob morebitni komercializaciji.
* Slabo, ker je risanje grafa z osnovnimi primitivi bolj ročno delo kot uporaba namenske grafične knjižnice (sprejemljivo za en preprost graf).
