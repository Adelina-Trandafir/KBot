# SLICE-ME07-01 - KBotAdmin: pagina «Triggere»

Cererea operatorului (30.11.2026): o pagina noua in «Baze de date», langa «Interogare pe SURSA», din care triggerele jurnalului de randuri (JRN1-01) se aduc la zi pe toate bazele odata sau pe rand, cu starea in timp real si cu istoricul schimbarilor de triggere si slice-ul care le-a adus. Comenzile de triggere ies din «Comenzi».

## Ce s-a schimbat

- **Revizii.** O revizie = o stare a schemei de triggere generate din `AVACONT_SURSA` (sablonul spre care se sincronizeaza unitatile; triggerele nu se pun acolo). Se genereaza cu un inlocuitor in locul numelui bazei, deci nu depinde de o baza anume. Prima data cand pagina (sau «Aplica») vede schema schimbata, noteaza o revizie noua in `AVACONT_JURNAL.JRN_TriggerRevisions`, cu triggerele adaugate / schimbate / scoase si tabelele lor.
- **Slice-ul, automat** (hotararea operatorului): slice-ul generatorului (`GENERATOR_SLICE` langa `GENERATOR_VERSION` in `journal_triggers.py`) cand s-a schimbat generatorul, plus numele interogarilor rulate pe SURSA de la revizia trecuta care ating o tabela citita de triggerele schimbate (registrul `Interogari_Unice`, numele lor vin din fisierul .sql). «necunoscut» cand nimic nu explica schimbarea.
- **Starea pe baze**, recalculata la fiecare deschidere: la zi / lipsa / in urma / in plus / tabele fara jurnal, pe fiecare unitate si pe `AVACONT_COMUN`, plus revizia la care a adus-o ultimul «Aplica» fara erori (`JRN_TriggerDbs`). In revizii: «Baze» (cate au ajuns la ea) si «Inca de aplicat pe».
- **«Aplica»** pe baza aleasa in arbore sau, cu «TOATE BAZELE», pe toate unitatile si pe `AVACONT_COMUN`; progresul serverului apare in caseta de jos pe masura ce lucreaza (o linie pe baza, cate una la 50 de triggere, fiecare eroare). **«Scoate»** pe o singura baza. Ambele cer confirmare si intra in `JRN_Operations` (KBOTADMIN).
- **«Ultimele randuri»** (mutata din «Comenzi», hotararea operatorului): ultimele 200 de randuri din jurnal pentru baza aleasa sau pentru toate; dublu clic arata valorile intregi. Dublu clic pe o revizie arata slice-urile, tabelele si bazele ramase.
- `journal_triggers.apply` citeste corpul triggerelor o singura data pe baza (nu o data pe trigger: `information_schema.TRIGGERS` e lent) si raporteaza progresul.
- Cele patru comenzi «Jurnal - ...» au iesit din «Comenzi». Verbul `journal-triggers` ramane pentru linia de comanda.

## Fisiere

- `sql/ME07_01_triggere_revizii.sql` (nou)
- `PYTHON/routes/admin_cli/journal_page.py` (nou)
- `PYTHON/routes/admin_cli/journal_triggers.py`, `admin_cli.py`, `admin_ops.py`
- `KBotAdmin/Views/TriggersView.vb`, `TriggersView.Designer.vb` (noi)
- `KBotAdmin/Server/Dtos.vb`, `KBotAdmin/MainForm.vb`, `KBotAdmin/MainForm.Designer.vb`
- `docs/PLANS/PLAN_JRN0_JURNAL_OPERATII.md`

## Probe

KBotAdmin compilat curat (0 avertismente, 0 erori); Python `py_compile` curat. Nimic rulat, pagina nevazuta pe ecran.

## Neverificat / ramas

- Ordinea de rulare: `sql/ME07_01_triggere_revizii.sql` ca root, fisierele de server publicate, apoi pagina.
- Prima deschidere noteaza revizia 1 («SLICE-JRN1-01»). `000_DEMO`, pe care triggerele au fost puse inainte, apare «la zi», dar fara revizie pana la primul «Aplica» pe ea (care nu mai are ce face si doar noteaza revizia).
- Timpul unui «Aplica» pe toate bazele (circa 560 de triggere pe baza) nu e masurat.
- Legarea de slice citeste tabelele din textul interogarilor de pe SURSA; o schimbare de structura facuta altfel apare cu «necunoscut».
- `AVACONT_COMUN` nu se sincronizeaza din SURSA: are stare, dar schimbarile ei nu intra in revizii.
