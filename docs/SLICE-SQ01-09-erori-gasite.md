# Erori găsite în codul existent (SLICE-SQ01-09)

Cerută de operator (17.12.2026). Toate existau **înainte** de modificări. Constatările sunt din codul local; serverul poate rula altă variantă.

## Reparate

| # | Ce se întâmpla | Unde | Slice |
|---|---|---|---|
| 1 | Comanda de **stare a serverului** se oprea cu `invalid choice: 'ps'`: două funcții `_run`, a doua o înlocuia pe prima. | `routes/admin_cli/admin_cli.py` | ME01-58 |
| 2 | **Modificarea unei facturi storno** în VERCON se oprea: `old_day` nedefinit. | `routes/vercon/documents.py`, `edit_storno` | VC09-19 |
| 3 | `ensure-role` se oprea: `_role_id` neimportat. | `routes/admin_cli/admin_cli.py`, `cmd_ensure_role` | ME01-58 |
| 4 | Amortizare: pentru un mijloc fix din altă gestiune apărea o eroare internă (`NomError` neimportat), nu mesajul «Activul nu aparține gestiunii». | `routes/vercon/depreciation_read.py` | VC19-02 |
| 5 | Actualizarea programului: o valoare greșită la driver dădea altă eroare (`block[version]` în loc de `block["version"]`). | `routes/update.py`, `_validate_driver` | ME01-59 |
| 7 | Aceeași normalizare a codului fiscal, scrisă de două ori. | `utils/partner_accounts.py`, `routes/admin_cli/facturi_plati_cui.py` | SQ01-09 |
| 11 | `config.py` de pe calculator (fals, «mock») era trimis la publicare. | `PYTHON/.pushignore` | ME01-60 |
| 16 | Catalogul era în urma codului la un fișier. | `routes/vercon/report_query.py` | SQ01-09 |

Greșelile 1–5 nu erau prinse de niciun test.

## Rămase deschise

| # | Problema | Unde |
|---|---|---|
| 6 | Șase triggere de jurnal folosesc coloane care nu mai există (de ex. `CodProgBug`); pe copia locală nu se pot crea. Neverificat pe server dacă scrierea dă eroare sau doar nu se jurnalizează; alte baze neverificate. | `000_DEMO`: `ORG_BugetCheltuiala`, `ORG_BugetVenit` (câte 3) |
| 8 | VERCON normalizează codul fiscal puțin altfel în SQL (păstrează literele cu diacritice). Pe cele 805 de parteneri din `000_DEMO` rezultatul e identic. Lăsat așa. | `utils/vercon_suppliers.sql` față de `utils/partner_accounts.fiscal_sql` |
| 9 | A treia regulă, diferită: scoate doar «RO» din față, păstrează punctele și spațiile. Lăsat așa. | `routes/admin_cli/admin_demo.py`, `_norm_sql` |
| 10 | Funcții identice în mai multe fișiere: `_schema` (3), `_count` (2), `_tabela_exista` (2), «îngheață zecimalele gestiunii» (2). Lăsate așa. | `routes/admin_cli/`, `routes/forexe/`, `routes/vercon/` |
| 12 | Lista de pachete nu conține pachetele de bază ale serverului (Flask, conectorul MariaDB, pandas etc.). | `PYTHON/requirements-*.txt` |
| 13 | Fișiere vechi rămase lângă cod. | `PYTHON/routes/ord.old`, `ord_v4.old`, `ord_v5.old` |
| 14 | Import circular: modulul se încarcă doar dacă nu e primul cerut; în aplicație merge. | `KbotMobil/authors.py` ↔ `KbotMobil/documents.py` |
| 15 | În jur de 280 de importuri nefolosite. | tot `PYTHON` |
| 17 | `routes/auth/auth.py` e ignorat de git, dar are intrări în catalog: pe o copie nouă acele intrări nu pot fi verificate. | `.gitignore` |
| 18 | **Citiri după poziție:** 162 în 53 de fișiere (cele mai multe în FOREXE, `inregistrare`, `KbotMobil`). O coloană adăugată în mijlocul unui SELECT strică codul fără eroare. Nu se migrează; interogările lor sunt blocate la editare în KBOTADMIN (lista: `KBotAdmin/Json/sql_blocate.json`). | tot `PYTHON` |

După «Aplică local» pe un șablon, KBOTADMIN scrie în Python paranteze duble (`cursor.execute((...))`) și le notează și în catalog. Programul merge; e doar urât.

## Teste care picau deja

Pe codul nemodificat, pe copia locală a lui `000_DEMO`.

| Fișiere | Câte | Cauza |
|---|---:|---|
| `test_adechit.py`, `test_adechit_annual.py`, `test_adechit_excel.py` | 3 fișiere | importă pachetul `ADECHIT`, care nu mai există; rămase în urmă |
| `test_forexe_ddf`, `_istoric`, `_plati`, `_receptii`, `_rezervari`, `_sumar` | 67 erori | datele de test nu completează `Clasificatii.Sector` (fără valoare implicită); rămase în urmă față de schemă |
| `test_forexe_tree` | 10 erori | datele de test încalcă o cheie străină din `FX_Indicatori` |
| `test_forexe_asociere`, `test_forexe_prelucrare_route` | 20 picate | 16 rămase în urmă (baza falsă nu cunoaște interogări noi); 4 au alt mesaj, **de verificat** |
| `test_forexe_prelucrare_asociere` | 4 picate | 3 rămase în urmă (argument nou `idrh_scrise`); 1 nu mai refuză o decizie invalidă, **de verificat** |
| `test_legacy_retired` | 2 picate | rutele de migrare sunt scoase din program |
| `test_forexe_ddf_director`, `_prelucrare_live`, `_prelucrare_pasi`, `_prelucrare_unitate` | 4 picate | rezultat diferit de cel așteptat; **de verificat** (pot depinde de datele din `000_DEMO`) |

**«De verificat» înseamnă că nu se știe dacă greșește testul sau programul.**
