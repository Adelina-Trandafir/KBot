# SLICE-JRN1-01 - jurnalul randurilor: generatorul si verificarea triggerelor

Etapa 1 din [planul JRN0](../PLANS/PLAN_JRN0_JURNAL_OPERATII.md).

## Ce s-a schimbat si de ce

- Baza `AVACONT_JURNAL` cu `JRN_Rows` (randurile vechi/noi) si `JRN_Triggers` (ce s-a instalat, pentru verificare), plus drepturile contului AVACONT (scriere in jurnal, `TRIGGER` pe `AVACONT_COMUN`).
- Generatorul `journal_triggers.py`: trei triggere pe tabela (`_ai`, `_au`, `_bd`), din `information_schema` al bazei tinta. Stergerea scrie si randurile pe care le sterg sau le golesc cheile externe (CASCADE / SET NULL), pe tot lantul (pana la 6 niveluri; o autoreferinta nu se urmeaza). Fara coloane de fisier sau secrete; tabelele excluse si cele fara cheie primara nu au jurnal. Corpul are `CONTINUE HANDLER`, deci o scriere esuata in jurnal nu opreste salvarea.
- Verificarea compara generatul de azi cu ce e pe server si cu ce s-a inregistrat la instalare (amprente), fara sa citeasca SQL. «Aplica» reface doar ce nu e la zi.
- In KBotAdmin, triggerele se verifica, se aplica si se scot din pagina «Triggere» (SLICE-ME07-01; comenzile «Jurnal - ...» puse aici in «Comenzi» au fost mutate acolo). Verb CLI `journal-triggers` (si pentru `AVACONT_COMUN`).
- `vercon_bc_delete.py` si `vercon_oi_golire.py` ignora `trg_jrn_`: altfel ar refuza orice baza cu jurnal (in plan era etapa 3; mutat aici pentru ca proba pe `000_DEMO` le-ar fi blocat).

## Fisiere

- `sql/JRN1_01_jurnal_randuri.sql` (nou)
- `PYTHON/routes/admin_cli/journal_triggers.py` (nou)
- `PYTHON/routes/admin_cli/admin_cli.py` (comenzile si verbul)
- `PYTHON/routes/admin_cli/vercon_bc_delete.py`, `PYTHON/routes/admin_cli/vercon_oi_golire.py`
- `docs/PLANS/PLAN_JRN0_JURNAL_OPERATII.md`

## Probe

`py_compile` curat pe fisierele Python atinse. Fara KBotAdmin modificat (nu e de compilat).

Proba operatorului pe `000_DEMO` (29.11.2026), SQL de mana, in tranzactii anulate la final:

- Adaugare (A), doua modificari dintre care una doar de litere mari (2 x M), modificare fara schimbare (nimic), modificare cu `@jrn_skip = 1` (nimic), stergere (S): toate cum trebuie.
- Stergerea unui angajament: in jurnal, cu `FromCascade = 1`, exact randurile pe care le avea in `FX_Indicatori` (1), `FX_Istoric` (12), `FX_Receptii_H` (2), plus `FX_Receptii`, `FX_Plati`, `FX_Rezervari`, `FX_Receptii_R`, `FX_Receptii_RHR`.
- Stergerea unei revizii DDF: atasamentele (2), imaginile lor (2), rezervarea (1) cu imaginile ei (2), `FX_DDF_REV_SA` / `_SB`; niciun continut de fisier in jurnal (`DateFisier`, `Continut`, `Bucati` absente).
- `@jrn_failed` gol la toate (nicio scriere esuata).
- 30.11.2026, cu jurnalul binar pornit (etapa 0, `log_bin_trust_function_creators` ON): «Jurnal - triggere (aplica)» pe `000_DEMO` a rulat fara eroare.
- Prima incercare a picat pe eroarea 1451: un angajament cu ordonantari nu se poate sterge (`FX_ORD` -> `FX_DDF` fara cascada; la fel `FX_NoteCAB_Corectii` -> `FX_Angajamente`). Nu tine de jurnal.

## Proba de facut de operator (in ordine)

1. Ca root: `sql/JRN1_01_jurnal_randuri.sql`, apoi `sql/JRN1_02_jurnal_operatii.sql`.
2. Fisierele de server publicate.
3. KBotAdmin > Comenzi, baza `000_DEMO`: «Jurnal - triggere» (toate «lipseste»), apoi «Jurnal - triggere (aplica)», apoi din nou «Jurnal - triggere» (toate «la zi», fara erori). (facuta asa, inainte de ME07-01; de acum din pagina «Triggere»)
4. In K-BOT / VERCON / AVACONT pe `000_DEMO`: o adaugare, o modificare, o stergere care sterge si copii (de ex. un document cu pozitii). «Jurnal - ultimele randuri» trebuie sa le arate, cu operatia (`OpKey`) completata.
5. O preluare mare din FOREXE: timpul in `forexe_timing.log`, fata de o preluare de dinainte.

## Neverificat / ramas

- **Dubluri in cascada:** un rand la care cascada ajunge pe mai multe cai se scrie o data pe fiecare cale (proba: `FX_Istoric` 19 scrieri pentru 12 randuri, `FX_Receptii` 12 pentru 2). Recuperarea il reface o data; jurnalul creste insa de cateva ori la stergerile mari. Corectura (o singura scriere pe tabela, cu `UNION` intre cai) nu e facuta.
- Neincercate: `SET NULL` in cascada (`FX_ORD_TBL` -> `TZ_Oper`), forma valorilor `double` / `decimal` / `datetime(3)` in JSON (nu s-au citit valorile), operatiile din aplicatie (`OpKey` completat), timpul in plus la FOREXE.
- **Pana la etapa 3, dupa orice sincronizare de schema pe o baza cu jurnal se ruleaza «Jurnal - triggere (aplica)»** (sincronizarea nu reface inca triggerele).
- `@jrn_failed` se numara, dar nu il citeste nimic.
- Randurile schimbate de `ON UPDATE CASCADE` nu se scriu (cum spune planul).
- `AVACONT_COMUN`: doar prin verbul `journal-triggers`; butonul vine cu etapa 3.
