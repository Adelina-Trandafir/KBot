# SLICE-AV19-07 — sume negative la solduri (01.12.2026)

Plan: `PLAN_FURNIZORI.md` §6.4 (H15, H21). Numarul: primul liber dupa AV19-06 (planul le da numar liber cand se fac).

## Ce s-a schimbat si de ce

Soldurile initiale si rulajele pe conturi si pe parteneri pot fi negative (exista solduri introduse negativ).

- SQL: `sql/AV19_07_01_sume_negative.sql` (interogare unica, TOATE BAZELE, **nerulata**) scoate `CK_TZ_Solduri_Conturi_Pozitiv` si `CK_TZ_Solduri_Parteneri_Pozitiv`.
- Server: `plan_cont/solduri.py` (`_suma`, folosita si de `solduri_parteneri.py`) nu mai refuza minusul.
- Client: `PlanContConturiView`, `PlanContSolduriView`, `ParteneriForm.Solduri` accepta sume negative; mesajele nu mai spun «cel putin zero».
- `AVC.Migrator`: `AvcSoldContStep` si `AvcParteneriSiStep` nu mai opresc pe solduri negative (le migreaza ca atare); scoase `HasNegativeAmount`.
- Ajutor: `plan-conturi.md`, `parteneri.md` (0000-204).

## Verificare

`dotnet build` KBot.App si AVC.Migrator; server compilat. Nimic rulat, nevazut pe ecran. Scriptul se ruleaza odata cu publicarea serverului; pana atunci
baza refuza minusul. Un total sau un raport care presupunea sume pozitive nu a fost cautat.
