# SLICE-ME01-43 - AVC.Migrator: un singur drum de migrare («Migreaza v2» unit cu migrarea normala, pana la operatiile contabile)

Data: 27.11.2026. Cerere: unirea migrarii v2 cu cea normala pana la operatiile contabile; restul se hotaraste ulterior.
Hotarari: soldurile initiale se incearca (un singur an, 2026); drumul vechi de «cod client» nu mai e necesar, dar drumul nou
trebuie sa migreze si codul partenerilor; raman cele trei butoane, cu bife pe pasi.
Plan: [PLAN_AV_MIGRARE_CONFIGURARI.md](../PLANS/PLAN_AV_MIGRARE_CONFIGURARI.md). Regulile pe pasi: [README AVC.Migrator](../../src/AVC.Migrator/README.md).

## Ce s-a facut si de ce

- O singura lista de pasi (`AvcCatalog.Create`): Subunitati, Plan de conturi, Parteneri, Jurnale, Sabloane de operatii, Sabloane
  de salarii | Solduri pe conturi, Solduri pe parteneri, State de salarii, Operatii, Plati, E-Factura. Butonul «Migreaza v2» si
  `AvcContext.V2` au disparut; pasii de configurare lucreaza numai pe cheile din Access (regulile v2). Pasii vechi (plan de
  conturi cu solduri, jurnale pe sector-sursa, «Cod client pe parteneri», ramurile vechi ale sabloanelor) au fost stersi.
- **Parteneri**: pe un partener existent (unitate + cod) se completeaza numai `CodClient`, cand e gol si Access il are
  (`AvcBulk.FillEmpty`). Citire facuta a cererii «in ruta noua trebuie sa migram si codul partenerilor»: cheia ramane unitate +
  cod, fara legare prin codul fiscal si fara unire cu `;` (regula veche).
- **Solduri pe conturi**: pas nou (`AvcSoldContStep`), nebifat implicit. Cont lipsa, sold negativ sau acelasi simbol cu sold in
  doua randuri Access = blocaj; sold existent = ramane, cu avertisment daca sumele difera.
- **Solduri pe parteneri**: contul numai dupa `SimbolCont`; verificarea vede si partenerii pe care ii scrie pasul «Parteneri» din
  aceeasi rulare; nebifat implicit.
- **Sabloane de salarii**: verificarea ii spune pasului «State de salarii» ce aduce (dupa numerele din Access); la scriere statele
  citesc sabloanele din tinta, in aceeasi tranzactie.
- Datele (State de salarii, Operatii, Plati, E-Factura): neschimbate in afara de texte; de hotarat ulterior.
- `AvcMigratorForm.vb` impartit: grila unitatilor si registrul in `AvcMigratorForm.Units.vb`.

## Fisiere (`src/AVC.Migrator/`)

- Noi: `AvcSchemaKeys.vb`, `Configurari/Parteneri/AvcParteneriStep.vb`, `Configurari/PlanCont/AvcSoldContStep.vb`,
  `Configurari/Jurnale/AvcJurnaleSet.vb`, `Views/AvcMigratorForm.Units.vb`.
- Mutate: `V2/AvcBulk.vb`, `V2/AvcKeyLookup.vb` -> radacina; `*Step.V2.vb` -> `*Step.Write.vb`;
  `AvcMigratorForm.V2.vb` -> `AvcMigratorForm.Run.vb`; pasii v2 de conturi si jurnale in locul celor vechi.
- Sterse: folderul `V2/`, `Configurari/Parteneri/AvcParteneriCodClientStep.vb`.
- Modificate: `AvcCatalog.vb`, `AvcContext.vb`, `AvcSql.vb`, `AvcStep.vb`, `AvcPlanContSet.vb`, `AvcParteneriSiStep.vb`,
  `AvcSablonOperatiiStep.vb`, `AvcSablonSalariiStep.vb`, `AvcStatSalariiStep.vb`, `AvcPayrollKeys.vb`, `AvcOperatiiLookups.vb`,
  `AvcSablonLinks.vb`, `AvcMigratorForm.vb` + `.Designer.vb`, `AVC.Migrator.vbproj`, `README.md`.

## Capcane intalnite

- `sed -i` din Git Bash scoate CR-urile din fisiere; scripturile de editare trebuie sa pastreze terminatiile de linie.
- Visual Studio deschis poate tine scurt un fisier la scriere (`UNKNOWN: open`); scriptul reincearca.

## Test

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat, nicio baza atinsa, fereastra nevazuta.

## Neverificat / amanat

- De probat pe `000_DEMO`: «Citeste» -> «Verifica» -> «Migreaza», intai fara solduri, apoi cu ele; completarea codului de client
  pe parteneri existenti.
- De hotarat: State de salarii, Operatii, Plati, E-Factura (raman bifate implicit, ca pana acum).
- Partenerii nu se golesc cu «Golire date contabile».
