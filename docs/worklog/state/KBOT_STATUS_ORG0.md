# K-BOT — STATUS, slice family ORG0 (robotul Finantare.Org)

Cererea operatorului 04.12.2026: robot care intră pe finantare.org, descarcă XML-ul bugetului (F1103) și îl arată într-un arbore; contul se ține per unitate în Setări. Familie nouă, ca ANAF/TRAY/KE. Numerotare ORG0-01, ORG0-02, … **Next free: ORG0-03.** Plan: [PLAN_ORG0.md](../../PLANS/PLAN_ORG0.md).

## Registry

| Slice | Name | Status | Worklog(s) | Notes |
|------:|------|--------|-----------|-------|
| ORG0-01 | **Robotul Finantare.Org:** contul unității în Setări › «Finantare.Org» (parolă criptată pe server), `finantare - Buget.wfl`, descărcarea ultimului buget cu dată al sectorului din bara de sus, arbore cu fișierul F1103 | GATA pe cod (build curat, 0 avertismente); **nimic rulat**: robotul, scriptul SQL și ruta de server neprobate; pagina nevăzută pe ecran; nimic comis | `SLICE-ORG0-01-robot-finantare-org.md` | Server: `sql/ORG0_01_finantare_cont.sql`, `PYTHON/routes/forexe/finantare_cont.py` (de dus de mână). Ajutor 0000: secțiunea din `contabil/setari.md`. |
| ORG0-02 | **Istoricul versiunilor de buget:** toate versiunile cu dată (apoi doar cele noi), sector 02 fix (bara de sus nu contează), tabele `ORG_Buget` / `ORG_BugetCheltuiala` / `ORG_BugetVenit` legate doar prin `IdClsf` / `IdClsfV`, arbore cu istoricul; după prima rulare: bugetul se ia numai dacă CUI-ul lui e al unității, fișierele descărcate se refolosesc | Prima rulare (Adelina): robotul a descărcat 15 versiuni (altă unitate decât DEMO, refuzate); corecțiile GATA pe cod (build curat), **nerulate**; `finantare_buget.py` de publicat din nou; nimic comis | `SLICE-ORG0-02-istoric-bugete.md` | Server: `sql/ORG0_02_buget_istoric.sql`, `PYTHON/routes/forexe/finantare_buget.py` (de dus de mână, după ORG0-01). |

## Current focus

- **ORG0-02 (04.12.2026).** După republicarea `finantare_buget.py`, Adelina probează în `030_SCTC` salvarea din fișierele deja descărcate.

## Open threads

- **Numărul slice-ului ORG0-01:** cererea a scris «SLICE-ORG0-mm»; s-a presupus ORG0-01. De confirmat.
- **Server:** scripturile ORG0_01 și ORG0_02 pe SURSA + «Sincronizează unitățile»; publicarea `finantare_cont.py`, `finantare_buget.py` și `routes/forexe/__init__.py` cu repornire; `cryptography` și `EF_TOKEN_KEY` trebuie să existe pe server.
- **Locul paginii:** Setări; de confirmat că e locul dorit.
- **Verificări la prima rulare:** login-ul (fără jurnal), evenimentul de descărcare pe blob, închiderea ferestrei de export între versiuni, paginarea sau selectorul de an al tabelului de pe site, liniile refuzate pentru clasificație, `PinWindowGuardian` la un runner fără FOREXE, ce scriu jurnalele de depanare despre variabilele executorului.
- **Ajutor de actualizat:** nimic (secțiunea din `setari.md` actualizată, eticheta `ORG0-02`); capturile paginii «Finantare.Org» nefăcute.
