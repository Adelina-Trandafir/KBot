# SLICE-CAB0-01 - «Simbol cont» completat pentru orice sector din nomenclator

Cerut de Adelina (07.12.2026), in fereastra «Operatiuni necorelate»: pentru sectorul 01A cele doua
casute «Simbol cont» ramaneau goale si blocau «Salveaza tot». «Trebuie sa fie PENTRU ORICE SECTOR».

## Ce s-a schimbat si de ce

- Cauza: K-BOT avea in cod o singura pereche, sector `02` -> `24` (din nota-model NOTA CAB 23).
- Acum perechile vin din `AVACONT_COMUN.DefaSS` / `DefaSSS` (nomenclatorul folosit si la importul
  extraselor). `GET /api/forexe/note-cab/pregatire` intoarce in plus `prefixe_cont`
  (`{"01": "23", "02": "24"}`): doar inceputurile de conturi de cheltuiala (23/24/25/27/29); litera
  sursei vine de la operatiune / indicator. Un sector cu doua inceputuri diferite nu se completeaza.
- Simbol = inceput + litera sursei + clasificatia (12 cifre): `01A` + `650301100206` ->
  `23A650301100206`.
- Randul de corectie: cand nomenclatorul nu da simbol, se mai copiaza cel de stornare DOAR daca
  indicatorul are aceeasi sursa si clasificatie (inainte se copia pe orice indicator).
- Casuta ramasa goala fiindca sectorul nu e in nomenclator: rândul de stare spune asta.
- Un sector nou se adauga in `DefaSS` / `DefaSSS`, fara schimbare de cod.
- Mai intai se discutase citirea simbolului din extrasele de cont; s-a ales nomenclatorul, care merge
  si fara extrase importate.

## Fisiere

- `PYTHON/routes/forexe/note_cab.py`
- `src/KBot.Domain/CabCorrectionNotes.vb`, `KBot.Domain.vbproj` (1.2.26.0)
- `src/KBot.Api/ApiClient.CabNotes.vb`, `KBot.Api.vbproj` (1.0.36.0)
- `src/KBot.App/KBotForm/Views/NoteCab/CabNoteForm.vb`
- `src/KBot.App/HelpContent/contabil/notecab.md` (eticheta `CAB0-01`)
- `tools/HelpCheck/Check-Help.ps1` (verificatorul recunoaste familia CAB0)

## Teste

- `dotnet build src\KBot.App\KBot.App.vbproj -c Debug`: 0 avertismente, 0 erori.
- `note_cab.py`: verificata doar sintaxa.
- Testele nu s-au rulat (regula). Fereastra nu a fost rulata.
- `Check-Help.ps1` raporteaza sectiuni fara eticheta in alte pagini (ex. `ordonantare-din-plata.md`).

## Neverificat / amanat

- Serverul de publicat INAINTEA actualizarii aplicatiei: cu serverul vechi aplicatia noua nu mai
  completeaza niciun simbol, nici pentru sectorul 02.
- Randurile din `DefaSS` / `DefaSSS` au fost citite din dump-ul `MariaDB_Schema` (22.09.2026), nu de pe
  server. Acolo exista doar sectoarele 01 si 02.
- Cererea initiala («SimbolCont sa nu fie obligatorii pana nu exista date contabile») NU e facuta:
  casutele raman obligatorii (formularul F1135 respinge un simbol gol).
