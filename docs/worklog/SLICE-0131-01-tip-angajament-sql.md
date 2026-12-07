# SLICE-0131-01 - tipul angajamentului: SQL

## Ce s-a schimbat si de ce
Angajamentele primesc un tip (salarii, burse, alocații CES, transport elevi, transport cadre); fără tip = per furnizor.
Un tip are multe angajamente, deci o coloană `FX_Angajamente.IdTip` (NULL implicit) + nomenclator în AVACONT_COMUN.
Salariile se mută din vechiul marcaj; coloanele `Salarii` rămân, nefolosite. Plan: `docs/PLANS/PLAN_0131_TIP_ANGAJAMENT.md`.

## Fisiere
- `sql/0131_01_comun_tip_angajament.sql` (o dată, pe AVACONT_COMUN)
- `sql/0131_01_sursa_idtip.sql` (pe SURSA, apoi sincronizare)
- `sql/0131_01_interogare_unica.sql` (pe fiecare unitate; ia în seamă marcajul de pe angajament SAU de pe DDF)

## Teste
Niciunul. Scripturile nu au fost rulate.
