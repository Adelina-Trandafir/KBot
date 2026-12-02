# SLICE-AV20-06 — serverul burselor: citire si import din Excel (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §1.1, §5.1, §5.4, §7 si §9 pasul 2 (partea de server). Dupa [AV20-05](SLICE-AV20-05-migrare-burse.md). Sub-felie data de Adelina (02.12.2026).
Ipoteza (spusa in chat): felia are numai serverul; pagina si fereastra de import din client sunt felia urmatoare. Salvarea operatiilor si eliminarea beneficiarilor raman pasii 3 si 4.

## Ce s-a facut

Pachet nou `PYTHON/routes/avacont/introducere_date/burse/`, inregistrat in `routes/avacont/__init__.py`:

- `burse.py`, rute:
  - `GET /api/avacont/burse/context?idsubunitate&an`: subunitatea si lunile anului (copii, cati operati, total);
  - `GET /api/avacont/burse/banci?idsubunitate&idluna`: bancile cu randuri in luna (copii, operati, neoperati, total, total neoperat, partener, conventie);
  - `GET /api/avacont/burse/beneficiari?idsubunitate&idluna&idbanca`: randurile unei banci (titular, copil, CNP, IBAN, suma, explicatie, operat, cel mai mic `NrOP` al ordinelor);
  - `POST /api/avacont/burse/import`.
  «Operat» = are rand in `TZ_BurseOper`.
- `burse_import.py`, importul, **totul sau nimic** (hotarare 02.12.2026): un singur rand gresit (CNP, IBAN, suma) opreste tot importul; nu se scrie nimic, nici luna;
  raspunsul `400` poarta `erori: [{foaie, rand, camp, valoare, motiv}]` cu toate randurile gresite, ca clientul sa le arate printr-un mesaj. Altfel, intr-o tranzactie: luna (daca lipseste),
  banca fiecarei foi (dupa `idbanca`, altfel dupa numele foii, altfel noua; partenerul si conventia alese pe foaie se pun pe ea, D4), randurile care nu sunt deja acolo.
  Dedublare dupa amprenta (D13): N randuri in fisier, M in luna ▸ se adauga N − M (niciodata negativ). Suma zero e lasata (ca in Access) si numarata. Suma negativa sau cu a treia zecimala = eroare
  (nimic nu se rotunjeste). Fara explicatie ▸ «Virament burse» (ca in Access). Numele raman ca in fisier; partenerul unui rand nu se cauta aici.
- `burse_reguli.py`: amprenta (acelasi text ca `AvcBurseFingerprint` din migrator, descris la inceputul fisierului), curatarea IBAN-ului (trim, fara spatii, litere mari) si a CNP-ului,
  verificarea CNP (`utils/persoane.cnp_of`) si a IBAN-ului (forma din `partner_accounts.is_iban` + 24 de caractere pentru `RO`; **fara** cifra de control, minimul cerut).

## Fisiere atinse

`PYTHON/routes/avacont/introducere_date/burse/` (`__init__.py`, `burse.py`, `burse_import.py`, `burse_reguli.py`, toate noi), `PYTHON/routes/avacont/__init__.py`, acest worklog, statusul.

## Verificare

- `py_compile` pe cele patru fisiere si pe `routes/avacont/__init__.py`: fara erori.
- NERULAT: nicio cerere, nicio baza, niciun fisier Excel; nevazut pe ecran; fara teste. Nu am comparat amprenta Python cu cea din migrator pe un exemplu (doar citite cap la cap); de verificat la primul import dupa o migrare.
- Server nepublicat (de impins de mana, dupa scriptul `AV20_03_01_burse.sql` pe toate bazele).

## Ramas / de stiut

- Cifra de control a IBAN-ului (mod 97) nu se verifica; de decis daca se adauga (in plan: «de confirmat»).
- Un IBAN care nu incepe cu `RO` trece doar de forma; nu se verifica lungimea pe tara.
- Banca noua nu primeste BIC (nu se deduce din IBAN aici); la salvarea operatiilor se vede ce trebuie.
- `Nr. crt` se salveaza daca e numar; altfel ramane gol.
- Lipsesc, pentru pasii urmatori: contextul de salvare (clasificatii, parteneri), salvarea, eliminarea beneficiarilor si stergerea unui rand neoperat (D2).
- Ajutorul: nicio schimbare vizibila pana la client; fara sub-felie `0000` acum.
