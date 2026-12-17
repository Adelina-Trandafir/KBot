# Erori găsite în codul existent, pe parcursul SLICE-SQ01-09

Cerută de operator (17.12.2026). Toate existau **înainte** de modificări. Nu au fost reparate în acest slice,
în afară de ce scrie «reparat». Constatările sunt din codul local; serverul poate rula altă variantă.

## Greșeli care opresc o funcție

| # | Ce se întâmplă | Unde | Cum am confirmat |
|---|---|---|---|
| 1 | Comanda de **stare a serverului** din unealta de administrare se oprește cu eroare. Există două funcții cu numele `_run`; a doua o înlocuiește pe prima, deci comanda pornește din nou programul cu argumentele lui `ps` și `openssl`. | `routes/admin_cli/admin_cli.py`: `_run` la linia 821 și la linia 1230 | **reparat** (ME01-58); înainte: `invalid choice: 'ps'`, după: merge pe copia locală |
| 2 | **Modificarea unei facturi storno** în VERCON se oprește cu eroare: se folosește `old_day`, care nu este definit. | `routes/vercon/documents.py`, funcția `edit_storno`, linia 556 | **reparat** (VC09-19); probat pe `000_DEMO` |
| 3 | Comanda `ensure-role` se oprește cu eroare: `_role_id` nu este importat (e definit în `admin_rights.py`). | `routes/admin_cli/admin_cli.py`, `cmd_ensure_role` | **reparat** (ME01-58); rulată pe copia locală |
| 4 | Amortizare: când mijlocul fix ales nu aparține gestiunii, în loc de mesajul «Activul nu aparține gestiunii» apare o eroare internă (`NomError` neimportat). | `routes/vercon/depreciation_read.py`, `read` | **reparat** (VC19-02); probat cu date forțate |
| 5 | Actualizarea programului: dacă fișierul cu ultima versiune are o valoare greșită la driver, în loc de mesajul despre ea apare altă eroare. | `routes/update.py`, `_validate_driver`, liniile 172 și 174 (`block[version]` în loc de `block["version"]`) | **reparat** (ME01-59); probat local |
| 6 | Șase triggere de jurnal folosesc coloane care nu mai există (de ex. `CodProgBug`). Pe copia locală nu se pot crea. | `000_DEMO`: `ORG_BugetCheltuiala` și `ORG_BugetVenit` (câte 3 triggere) | neverificat pe server dacă scrierea dă eroare sau doar nu se jurnalizează; alte baze neverificate |

După «Aplică local» pe un șablon, KBOTADMIN scrie în Python paranteze duble (`cursor.execute((...))`) și notează în catalog
și parantezele din afară. Programul merge; este doar urât. (Văzut în proba pe copia locală; cod neschimbat de acest slice.)

## Lucruri scrise de mai multe ori

| # | Problema | Unde | Stare |
|---|---|---|---|
| 7 | Aceeași normalizare a codului fiscal, scrisă de două ori. | `utils/partner_accounts.py` și `routes/admin_cli/facturi_plati_cui.py` | **reparat** în SQ01-09 |
| 8 | VERCON normalizează codul fiscal puțin altfel în SQL: păstrează literele cu diacritice, restul programului le șterge. Pe cele 805 rânduri de parteneri din `000_DEMO` rezultatul este identic. | `utils/vercon_suppliers.sql` față de `utils/partner_accounts.fiscal_sql` | lăsat așa |
| 9 | A treia regulă, diferită: scoate doar «RO» din față, chiar dacă nu urmează cifră, și păstrează punctele și spațiile. | `routes/admin_cli/admin_demo.py`, `_norm_sql` | lăsat așa |
| 10 | Funcții identice în mai multe fișiere: `_schema` (3), `_count` (2), `_tabela_exista` (2), «îngheață zecimalele gestiunii» (2). | `routes/admin_cli/`, `routes/forexe/`, `routes/vercon/` | lăsate așa |

## Curățenie și configurare

| # | Problema | Unde |
|---|---|---|
| 11 | `config.py` de pe calculator, deși «mock», trimite la adresele serverelor reale. | `PYTHON/config.py` |
| 12 | Lista de pachete a proiectului nu conține pachetele de bază ale serverului (Flask, conectorul MariaDB, pandas etc.). | `PYTHON/requirements-*.txt` |
| 13 | Fișiere vechi rămase lângă cod. | `PYTHON/routes/ord.old`, `ord_v4.old`, `ord_v5.old` |
| 14 | Import circular: modulul se încarcă doar dacă nu e primul cerut. În aplicație merge. | `KbotMobil/authors.py` ↔ `KbotMobil/documents.py` |
| 15 | În jur de 280 de importuri nefolosite. | în tot `PYTHON` |
| 16 | Catalogul de interogări era în urma codului la un fișier. **Reparat.** | `routes/vercon/report_query.py` |
| 17 | `routes/auth/auth.py` este ignorat de git, dar are intrări în catalog: pe o copie nouă a proiectului acele intrări nu pot fi verificate. | `.gitignore` |

## Teste care picau deja

Rulate pe codul nemodificat, pe copia locală a lui `000_DEMO`.

| Fișiere | Câte | Cauza | Ce pare a fi |
|---|---:|---|---|
| `test_adechit.py`, `test_adechit_annual.py`, `test_adechit_excel.py` | 3 fișiere întregi | importă pachetul `ADECHIT`, care nu mai există în proiect | teste rămase în urmă |
| `test_forexe_ddf`, `_istoric`, `_plati`, `_receptii`, `_rezervari`, `_sumar` | 67 erori | datele de test nu completează `Clasificatii.Sector`, care nu are valoare implicită. Codul aplicației o completează. | teste rămase în urmă față de schemă |
| `test_forexe_tree` | 10 erori | datele de test încalcă o cheie străină din `FX_Indicatori` | teste rămase în urmă față de schemă |
| `test_forexe_asociere`, `test_forexe_prelucrare_route` | 20 picate | 16: baza falsă din test nu cunoaște interogări noi din cod («unexpected SQL»); 4 au alt mesaj | 16 teste rămase în urmă; 4 de verificat |
| `test_forexe_prelucrare_asociere` | 4 picate | 3: funcția cere acum argumentul `idrh_scrise`; 1: nu mai refuză o decizie invalidă | 3 teste rămase în urmă; 1 de verificat |
| `test_legacy_retired` | 2 picate | rutele de migrare sunt scoase din program, deci răspund altfel decât așteaptă testul | teste rămase în urmă |
| `test_forexe_ddf_director`, `_prelucrare_live`, `_prelucrare_pasi`, `_prelucrare_unitate` | 4 picate | rezultat diferit de cel așteptat; ultimele trei pot depinde de datele din `000_DEMO` | de verificat |

**«De verificat» înseamnă că nu știu încă dacă greșește testul sau programul.**
Greșelile 1–5, acum reparate, nu erau prinse de niciun test.
