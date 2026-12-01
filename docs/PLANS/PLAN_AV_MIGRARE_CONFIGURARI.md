# Plan: migrarea speciala a configurarilor (AVC.Migrator)

Hotarat de operator (26.11.2026). Migratorul: SLICE-AV04-01 (`docs/worklog/SLICE-AV04-01-migrare-v2.md`). Serverul si ferestrele
K-BOT: doar cand spune operatorul.

## Ce aduce

Un singur an, o singura lista de pasi, un singur drum (27.11.2026, SLICE-ME01-43): subunitati, conturi, parteneri, jurnale,
sabloane (operatii si salarii). Soldurile initiale (pe cont si pe partener) se incearca la import: pasi separati, nebifati
implicit. State de salarii, operatii, plati si e-factura: de hotarat ulterior (pasii raman in program).

## Hotarari

- Anul nu intra in chei: se importa un singur an, 2026.
- Conturi: cheia unica e `SimbolCont`, singura. Acelasi cont in doua fisiere = un singur rand; nu conteaza al cui se
  pastreaza. Contul nu mai tine de subunitate: fiecare subunitate vede conturile sectorului-sursei ei.
- Conturile nefolosite, fara sold, pe care nomenclatorul comun le refuza: raman pe dinafara, cu avertisment (ca azi).
- Jurnale: codul (`CodJurnal`) e cheia primara; fara sector-sursa. Acelasi cod = un singur jurnal; denumirea nu e
  relevanta.
- Parteneri: toti, asa cum sunt in fiecare baza de date Access. Singura cheie folosita la aducerea din Access e
  (`IdUnitate`, `CodPartener`): daca exista deja in `Parteneri`, partenerul NU se migreaza (randul din K-BOT ramane
  neatins; avertisment cu diferentele); altfel intra cum e in Access. Codul fiscal nu leaga si nu muta nimic.
  Exceptie (27.11.2026): codul de client (`CodClient`) se completeaza pe randul existent cand e gol.
- Sabloane: un singur set. Regulile «primeste orice rand» si numerele din Access: `PLAN_AV03_SALARII.md`.
- Doua linii de aceeasi forma intr-un sablon: migrarea le aduce; salvarea sablonului si facturile / platile le refuza (27.11.2026).

## Fapte verificate (fisierele `baza2026_ISJ` si `baza2026_LOCAL`)

- `SimbolCont`: 351 + 302 conturi, niciunul comun (sector-sursa 01A / 02A face parte din simbol). In toate cele 653,
  simbolul din Access e identic cu cel compus de K-BOT, deci K-BOT il pastreaza deja.
- Parteneri: 72 de coduri sunt in ambele fisiere; la 57 codul fiscal e altul, la 56 denumirea e alta.
- Jurnale: 15 + 12, dintre care 11 coduri comune (16 coduri diferite).
- Sabloane de operatii: 52 de `IDA` sunt in ambele fisiere, cu alta explicatie la toate.
