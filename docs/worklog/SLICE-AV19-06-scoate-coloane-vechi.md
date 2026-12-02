# SLICE-AV19-06 — scoaterea a ce nu mai e folosit (01.12.2026)

Plan: [`docs/PLANS/PLAN_FURNIZORI.md`](../PLANS/PLAN_FURNIZORI.md), §10, §11.

## Ce s-a facut

`sql/AV19_06_01_scoate_ce_nu_mai_e_folosit.sql` (interogare unica, pe TOATE BAZELE, **nerulata**): verifica ca fiecare cont din coloanele vechi este in
`Parteneri_Conturi` (la furnizorul partenerului sau, fara furnizor, la partener), apoi scoate `Parteneri.ContIBAN`, `Parteneri.Banca`,
`Parteneri_Angajamente_Indicatori.ContBancar` si tabela `EF_FurnizorPartener`. Se opreste cu `Duplicate entry '...'` (numeste contul) fara sa scoata
nimic. Dupa ea: KBotAdmin «Triggere» pe bazele cu jurnal.

Verificat in cod ca nimic nu mai citeste coloanele (server: numai aliasuri ale conturilor din `Parteneri_Conturi`; `AVC.Migrator`: curatarea cauta
singura coloana `ContBancar` si tabela `EF_FurnizorPartener`; clientul nu le citeste).

## Neatins, cu motiv

- `Parteneri_Coduri`: nu mai e citita sau scrisa, dar tine date; se scoate cand spune operatorul.
- `Parteneri_Angajamente.CodFiscal`: ramane coloana (plan §9).
- `Parteneri_Angajamente_FaraFurnizor` / `..._Indicatori_FaraFurnizor`: salvarea facuta de `AV19_05_05`; se scot dupa ce operatorul a vazut ce contin.
- `sql/AV19_01_02`, `AV19_01_03` si celelalte scripturi AV19_01_*: vechi, nu se mai ruleaza.

## Verificare

Nimic rulat. Ordinea: `AV19_05_05` pe toate bazele, publicarea AV19-05, apoi acesta.
