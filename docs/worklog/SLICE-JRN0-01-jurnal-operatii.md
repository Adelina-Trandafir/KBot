# SLICE-JRN0-01 - jurnal de operatii si recuperare: planul

## Ce s-a schimbat si de ce

Operatorul cere un jurnal cat mai complet, din care sa se poata remedia sau recupera erori. S-a scris [planul JRN0](../PLANS/PLAN_JRN0_JURNAL_OPERATII.md), cu hotararile operatorului din 29.11.2026. Niciun cod, niciun SQL, nimic rulat pe server.

Hotararea care leaga: jurnalul randurilor = triggere generate din structura + verificare automata (triggerul care ar trebui sa existe comparat cu cel existent, fara analiza textului SQL). Un strat in Python prin care sa treaca toate scrierile a fost respins: circa 520 de comenzi de scriere in 113 fisiere, circa 70 compuse (`ON DUPLICATE KEY`, `INSERT IGNORE`, `INSERT ... SELECT`, `UPDATE` cu `JOIN`), pentru care stratul nu poate afla singur randurile vechi. Numaratoarea e aproximativa, facuta prin cautare in text.

## Fisiere

- `docs/PLANS/PLAN_JRN0_JURNAL_OPERATII.md` (nou)
- `docs/worklog/SLICE-JRN0-01-jurnal-operatii.md` (nou)
- `docs/worklog/state/KBOT_STATUS_JRN0.md` (nou)
- `docs/worklog/KBOT_STATUS.md` (rand in index)

## Probe

Niciuna (numai documente).

## Neverificat / ramas

- Jurnalul binar: `log_bin = OFF` (rezultat trimis de operator; presupus de pe serverul nou). Pornirea o face operatorul (etapa 0).
- Faptele despre schema vin din `MariaDB_Schema/` de pe acest PC, nu de pe server. Drepturile reale ale contului AVACONT nu au fost citite (doar `sql/0076_avacont_drepturi.sql`).
- Comportamentul triggerelor (cascade, forma valorilor in JSON, timpul in plus) nu a fost incercat.
- Etapele 1-5: neincepute.
