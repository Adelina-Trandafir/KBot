# Erori găsite în codul existent, pe parcursul SLICE-SQ01-09

Cerută de operator (17.12.2026). Toate existau **înainte** de modificări. Se completează pe măsură ce apar.
«Unde doare» spune dacă problema atinge programul de pe server sau doar testele.

## Atinge programul sau datele

| # | Problema | Unde | Stare |
|---|---|---|---|
| 1 | Șase triggere de jurnal folosesc coloane care nu mai există (de ex. `CodProgBug`). Pe copia locală nu se pot crea. | `000_DEMO`: `ORG_BugetCheltuiala` și `ORG_BugetVenit` (câte 3 triggere) | Neverificat pe server dacă scrierea dă eroare sau doar nu se jurnalizează. De regenerat triggerele. Alte baze neverificate. |
| 2 | Aceeași normalizare a codului fiscal este scrisă de două ori, cu același corp. | `utils/partner_accounts.py` (`fiscal_sql`) și `routes/admin_cli/facturi_plati_cui.py` (`_fiscal_sql`) | Intră în familia «cod fiscal». |

## Curățenie și configurare

| # | Problema | Unde |
|---|---|---|
| 3 | `config.py` de pe calculator, deși «mock», trimite la adresele serverelor reale. | `PYTHON/config.py` |
| 4 | Lista de pachete a proiectului nu conține pachetele de bază ale serverului (Flask, conectorul MariaDB, pandas etc.). | `PYTHON/requirements-*.txt` |
| 5 | Fișiere vechi rămase lângă cod. | `PYTHON/routes/ord.old`, `ord_v4.old`, `ord_v5.old` |
| 6 | Import circular: modulul se încarcă doar dacă nu e primul cerut. În aplicație merge. | `KbotMobil/authors.py` ↔ `KbotMobil/documents.py` |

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
