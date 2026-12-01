# SLICE-AV19-01 — `Parteneri_Conturi`: mai multe conturi pe partener (01.12.2026)

Plan: [`docs/PLANS/PLAN_PARTENERI_CONTURI.md`](../PLANS/PLAN_PARTENERI_CONTURI.md). Cererea operatorului; C1–C5 aprobate, coloanele vechi se scot in aceeasi felie.

## Ce s-a schimbat si de ce

- Un partener are acum o lista de conturi cu bancile lor. Titularul unui cont este codul fiscal normalizat (comun
  unitatilor) sau randul de partener (partener intern ori fara cod). `Parteneri_Angajamente_Indicatori` leaga contul
  prin `IdCont`, nu mai tine textul.
- Contul propus pe documente: cel «implicit», altfel singurul, altfel niciunul (alege operatorul).
- Serverul trimite si primeste in continuare `cont_iban` / `banca` (contul propus), ca programele K-BOT instalate,
  VERCON si portalul sa mearga neschimbate.
- «Parteneri»: tabelul de conturi, contul ales din lista pe codurile de angajament, alegerile «Parteneri interni» si
  «Beneficiari burse» (`PLAN_AV_BURSE.md` §5.2). Serverul le trimite numai la cererea `?grupuri=toate`. Salvarea
  pastreaza tipul partenerului; ANAF nu se aplica partenerilor interni si beneficiarilor de burse.
- Ordonantari: contul beneficiarului este lista cu conturile codului fiscal, in care se poate si scrie.
- «Facturi si plati» si «Contari»: codul de angajament vine din legaturile codului fiscal pe indicatorul clasificatiei
  (`Parteneri_Coduri` nu se mai citeste); cu mai multe coduri, sau conturi fara «implicit», alege operatorul.
- Importurile din Access (sincronizarea veche, «Preia date din Access», KBot.Migrator, AVC.Migrator) scriu conturile in
  tabelul nou. O valoare care nu este IBAN opreste lotul / verificarea si este numita.
- Un IBAN nou sau schimbat in «Parteneri» trebuie sa treaca si verificarea cifrelor de control.

## Ordinea de rulare (o face operatorul)

**NU SE RULEAZA (01.12.2026):** titularul conturilor se schimba, vezi
[`PLAN_FURNIZORI.md`](../PLANS/PLAN_FURNIZORI.md). Mutarea si serverul de mai jos se rescriu inainte de rulare si de
publicare. Verificarea pe toate bazele (operator): 10 baze se opreau, cu 34 de conturi de indicator pe codul unitatii si
2 valori care nu sunt IBAN in `014_SCSV` (corectate de operator). Dumpul `000_DEMO` din 01.12.2026 18:43: rulat numai
`AV19_01_01_sursa`; `Parteneri_Conturi` goala, coloanele vechi la locul lor, contul indicatorilor 13 si 29 golit.

0. Optional, inaintea oricarei schimbari: `sql/AV19_01_dry_run_toate.sql` in Navicat (numai citeste; pe fiecare baza spune
   daca datele ei ar opri mutarea si ce rand). Rulat din nou dupa pasul 1, arata si ca structura exista peste tot.
1. `sql/AV19_01_01_sursa.sql` pe AVACONT_SURSA, apoi «Sincronizare» cu baza dorita aleasa in arbore (fara modificari
   distructive).
2. Optional, de mana: `sql/AV19_01_verificari.sql` (numaratori, valori care nu sunt IBAN).
3. Interogare unica `AV19_01_02_mutare_conturi`. Tinta este baza aleasa in arbore (poate fi numai `000_DEMO`) sau
   «TOATE BAZELE»; AVACONT_SURSA ruleaza mereu prima, iar o baza care a rulat deja este sarita.
4. Publicarea fisierelor de server. **Priveste toate bazele** (un singur server): inainte de ea toate trebuie sa aiba
   structura si conturile mutate, altfel «Parteneri», ordonantarile, E-Factura si VERCON dau eroare (fara tabel) sau
   arata partenerii fara cont (tabel gol).
5. Dupa publicare, numai cand toate bazele au rulat pasul 3: interogare unica `AV19_01_03_scoate_coloane` (verifica,
   apoi sterge coloanele). Pana atunci coloanele vechi pot ramane.
6. Unde exista triggerele de jurnal: KBotAdmin «Triggere» ▸ aplicare.
7. Daca se folosesc conturi MariaDB de persoane cu drept VERCON: reaplicarea drepturilor (tabel nou citit).

## Fisiere atinse

- SQL: `sql/AV19_01_01_sursa.sql`, `AV19_01_02_mutare_conturi.sql`, `AV19_01_03_scoate_coloane.sql`, `AV19_01_verificari.sql`;
  `AV19_01_test_000_DEMO.sql` (proba din Navicat inaintea rularii pe toate: instructiunile din 02, neschimbate, intr-o
  tranzactie cu ROLLBACK; structura creata pe `000_DEMO` ramane); `AV19_01_dry_run_toate.sql` (verificare numai de
  citire pe toate bazele, cu conditiile de oprire din 02; nerulat).
- Proba pe `000_DEMO` (operator, 01.12.2026): trecuta, 313 parteneri si 24 indicatori cu cont, 249 conturi, 245 implicite,
  toti cei 24 de indicatori legati. Inainte, operatorul a golit contul a doi indicatori (13, 29) de pe legaturi ale codului
  unitatii: `000_DEMO` are ca cod fiscal de proba pe cel al unei firme care este si furnizor.
- Server: `utils/partner_accounts.py` (nou), `routes/avacont/introducere_date/operatii/NoteC_partener.py` (nou),
  `routes/forexe/parteneri_edit.py`, `partner_links.py`, `parteneri_access.py`, `parteneri_anaf_sync.py`, `ord_edit.py`,
  `routes/parteneri.py`, `routes/efactura/primite_parteneri.py`, operatii: `NoteC.py`, `NoteC_reguli.py`,
  `NoteC_contari.py`, `NoteC_contari_ajutatoare.py`, `NoteC_contari_calcul.py`, `NoteC_facturi_plati.py`,
  `facturi_plati.py`, `routes/vercon/partners.py`, `utils/vercon_suppliers.py`, `routes/admin_cli/privilege_policy.py`.
- Client: `KBot.Domain` (`Nomenclatoare.vb`, `OrdDraft.vb`, `EFacturaContari.vb`, `OperatiiInfo.vb`), `KBot.Api`
  (`ApiClient.Nomenclatoare.vb`, `ApiClient.vb`, `OrdEditContract.vb`, `ApiClient.EFactura.Contari.vb`,
  `ApiClient.Operatii.vb`), `KBot.App`: `ParteneriForm` (partial-uri noi `Conturi`, `Coduri`, `Solduri`, `CodFiscal`),
  `OrdBeneficiariPage`, `FacturiPlatiPage` (+`Cont`), `FacturiCumparareContarePage` (+`Cont`), `FacturiCumparareView`.
- Migratoare: `KBot.Migrator` (`PartnerAccounts.vb`, `TransferRunner.PartnerAccounts.vb` noi; `TransferRunner`, `TableMap`,
  `TableMaps`, `Verifier`, `Finding`), `AVC.Migrator` (`AvcPartnerAccounts.vb` nou; `AvcParteneriStep`,
  `AvcPartnerEnsure`, `AvcPartnerChanges`, pasii de sabloane).
- Versiuni: KBot.Domain 1.2.23.0, KBot.Api 1.0.33.0, KBot.Migrator 1.26.0.0.
- Ajutor: [SLICE-0000-202](SLICE-0000-202-ajutor-conturi-partener.md).

## Verificare

- `dotnet build KBot.sln`: 0 erori, 0 avertismente.
- Fisierele Python modificate se parseaza.
- Teste: nerulate (regula proiectului). Nimic rulat pe server; scripturile SQL nerulate; ferestrele nevazute pe ecran.

## Ramas neverificat / de stiut

- Numaratorile din plan sunt numai din `000_DEMO`; celelalte baze se vad la verificarile de la pasul 2.
- Un partener intern nu mai primeste coduri de angajament in operatii: codul unitatii nu leaga nimic (inainte, un rand
  `Parteneri_Coduri` al lui putea da un cod).
- `Parteneri_Coduri` nu este stearsa.
- Daca sincronizarea veche din Access mai este folosita nu se stie.
- Munca din AVC.Migrator este trecuta aici, nu pe o felie ME01.
