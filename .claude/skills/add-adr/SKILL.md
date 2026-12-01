---
name: add-adr
description: Use when a technical decision needs recording - choosing between libraries/approaches (e.g. a PDF generation library, a new data store, an architecture pattern), or when the user asks to "write an ADR" / "document this decision". Follows the existing docs/adr/ template and numbering.
---

# Write an ADR

SolarGuard records architecture decisions in `docs/adr/NNNN-kratek-naslov.md`, in Slovene, using `docs/adr/adr-template.md` as the structure. Existing ADRs (`0001`-`0004`) are the style reference.

## Steps

1. List `docs/adr/` and take the highest existing number; the new file is `NNNN-<kratek-opisni-naslov>.md` (next number, zero-padded to 4 digits, kebab-case title, no diacritics issues - keep it short like the existing ones).
2. Copy the structure from `docs/adr/adr-template.md`:
   - `# {naslov}` - short title naming the decision and the chosen solution (e.g. "PostgreSQL namesto NoSQL", not "Izbira baze").
   - `## Kontekst in problem` - 2-3 sentences, state which components are affected.
   - `## Obravnavane možnosti` - bullet list of real alternatives actually considered (2-4), not a single "obvious" choice dressed up.
   - `## Odločitev` - name the chosen option and the one or two decisive reasons.
   - `### Posledice` - bullets starting "Dobro, ker ..." / "Slabo, ker ...". Include at least one real downside - an ADR with no tradeoffs reads as unconsidered.
3. Write in the same terse, concrete style as the existing ADRs - no filler, no restating the template's placeholder text.
4. Link the new ADR from README.md's documentation list (`docs/adr/`) only if README lists individual ADRs (currently it links the folder, not individual files) - otherwise no README change is needed.

For a harder decision that deserves back-and-forth before committing to an ADR, use the `/grill-with-docs` skill instead of writing the ADR directly - it interviews first and produces the ADR as part of that process.
