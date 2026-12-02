# SLICE-ME01-46 - solduri initiale: pasi bifati implicit, doua tabele

Data: 29.11.2026. Cereri: «am nevoie sa se autobifeze cu celelalte randuri»; «sparte in 2 tabele:
TZ_Solduri_Conturi si TZ_Solduri_Parteneri», «eliminata» coloana `PartenerKey`. Utilizare:
[README AVC.Migrator](../../src/AVC.Migrator/README.md).

## Cauza

- Pasii «Solduri initiale pe conturi» si «Solduri initiale pe parteneri» porneau nebifati (ME01-43), iar fiecare
  «Citeste unitatile bifate» reface pasii, deci bifa pusa inainte se pierdea. Soldurile ramaneau nemigrate.
- `TZ_SoldInitial` tinea ambele feluri de solduri si avea nevoie de coloana calculata `PartenerKey` pentru cheia unica.

## Ce s-a facut

- `AvcSoldContStep`, `AvcParteneriSiStep`: pornesc bifati, ca restul pasilor. Se pot debifa din grila.
- Script nou `sql/AVACONT/Configurari/PlanCont/ME01_46_solduri_conturi_parteneri.sql` (numai `AVACONT_SURSA`):
  `TZ_Solduri_Conturi` (unic pe an + cont), `TZ_Solduri_Parteneri` (partener obligatoriu, unic pe an + cont +
  partener), ambele cu `CreatedAt` / `UpdatedAt`; scoate `TZ_SoldInitial` din sablon.
- `AV01_04_conturi_sursa.sql` nu mai creeaza `TZ_SoldInitial`; `AV01_04c_soldinitial_rulaje.sql` nu se mai ruleaza.
- Server: `solduri.py`, `solduri_parteneri.py`, `modificare_date/operatii/lista.py` (soldul partenerului),
  `conturi.py` (stergerea contului numeste ambele tabele). Campurile JSON sunt neschimbate.
- `AVC.Migrator`: cei doi pasi scriu in tabelele noi; mesajele trimit la scriptul nou.
- `KBot.Domain`: numai comentarii.

## Randurile existente

Nu se muta. Bazele unitatilor isi pastreaza `TZ_SoldInitial` cu randurile ei (sincronizarea SAFE nu sterge nimic);
codul nu o mai citeste. «Golire date contabile» goleste si tabelele noi (prefix `TZ_`).

## Ordinea la punere in functiune, pe alta baza

1. Scriptul pe `AVACONT_SURSA`.
2. «Sincronizare schema», SAFE, pe bazele unitatilor.
3. Serverul (cele cinci fisiere Python), impreuna cu pasul 2: codul vechi scrie in tabela veche, cel nou cere tabelele noi.
4. Migrarea cu `AVC.Migrator` nou.

## Test

- `dotnet build` pentru `AVC.Migrator.vbproj` (cu `KBot.Domain`): 0 erori, 0 avertismente.
- 29.11.2026, operator: script rulat, publicat si probat («am facut tot»); migrarea conturilor si a soldurilor
  inchisa, datele par sa fi ajuns corect.

## De stiut

- Un blocaj al soldurilor pe conturi (cont lipsa, sold negativ, acelasi simbol in doua randuri) opreste migrarea
  si cand soldurile nu au fost bifate de mana.

## 02.12.2026 - virament cu retinere stearsa din Access (sabloane de salarii)

Cerere: «va trece null la ele si vor ramane nelegate, sa le poate lega manual userul in kbot». Slice-ul curent: ME01-46.

- Cauza: in `Simache_ISJ`, articolul 3 «Salarii de baza» (10.01.01) are trei linii PC (IDPC 175, 176, 177) cu IDVAA
  138, 139, 140; `DefaSalariiVA` nu are acele numere. Verificarea oprea articolul intreg («plateste o retinere care nu
  se aduce»), iar de el atarnau 294 + 264 + 117 randuri de stat si 282 de operatii de salarii. Nicio stare nu foloseste
  cele trei linii (`SalariiPC`: 0 randuri).
- `AvcSalSet.AllRetentions`: toate IDVA din `DefaSalariiVA` al unitatii (si cele ascunse, si ale altor articole).
- `AvcSablonSalariiStep.ResolveArticle`: un virament al carui IDVAA nu este in `AllRetentions` NU mai blocheaza;
  se aduce cu `IDLVA` NULL (scrierea o facea deja) si apare ca avertisment «linii de virament care arata spre o
  retinere stearsa din Access». Retinerea ascunsa sau de la alt articol ramane blocaj, cu textul «(ascunsa sau in alt articol)».
- In K-BOT, `IDLVA` NULL inseamna «plateste articolul»: pana cand userul leaga linia de o retinere, ea se comporta asa.
- Access nu se modifica.

Test: `dotnet build AVC.Migrator.vbproj`: 0 erori, 0 avertismente. **Nerulat**: verificarea pe `Simache_ISJ` de refacut de operator.

## 02.12.2026 - pasul «Unitati si clasificatii» (unitate lipsa din `Unitati`)

Cerere: unitatea POCU lipseste din `Unitati` si blocheaza `Parteneri`; migratorul sa o creeze, cu clasificatiile ei, «cum se facea in
KBot.Migrator» (`TransferRunner.WriteUnitati` si harta `Clasificatii` din `TableMaps`). `CodProgram`: 0000002510 la 01A, 0000000000 la rest (10 cifre).

- Pas nou `AvcUnitatiStep` (`Configurari/Unitati/`), primul in `AvcCatalog`. Pentru fiecare unitate bifata fara rand in `Unitati`: `IdUnitate` din
  registru, `Detalii` = `UNIT.Detalii` > `AlteDetalii` > nume, `SursaSector` din registru (trebuie sa fie in `DefaSursaSector`), `An` 2026,
  `CodProgram` = `UNIT.CodProgram` (cand e gol: regula de mai sus), `Ascuns` 0.
- Clasificatiile: randurile din Access `Clasificatii` ale unitatilor bifate care lipsesc la unitate (cheia `IdUnitate` + `IdClsfAcc`). Coloanele din Access:
  `Capitol, Subcapitol, Articol, Alineat, Denumire`; `Sector`, `Sursa`, `SS` din `ClasificatieDerived` (KBot.Migrator), ca la KBot.Migrator.
  Fara `TOTAL` si `Trim1..4` (bugetul nu se aduce). Un rand pe care baza l-ar refuza (cod necunoscut in `DefaArticol` / `DefaClsfF` / `DefaTitlu` /
  `DefaSursaSector`, text gol sau prea lung) este lasat pe dinafara si numit (Atentie); un rand existent nu se schimba.
- La «Verifica», pasul pune in `AvcContext` `PlannedUnits` si `PlannedClassifications`: pasul Parteneri nu mai blocheaza unitatea care se creeaza, iar
  operatiile, statele si sabloanele de operatii gasesc clasificatiile care vin (id 0 la verificare; la scriere se citesc din baza, scrise de acelasi pas in aceeasi tranzactie).
- Textele care trimiteau la KBot.Migrator pentru clasificatii trimit acum la pasul nou.

Test: `dotnet build AVC.Migrator.vbproj`: 0 erori, 0 avertismente. **Nerulat**: «Verifica» pe Simache de refacut de operator.

## 02.12.2026 - plati: alocari cu evidentiere stearsa, ordine fara operatie

- Alocare cu `IdFactura` care nu mai este in `Oper` (7 la Simache_Local: 162, 233, 234, 241, 242, 329, 330): nu mai blocheaza; este lasata pe
  dinafara si numita ca atentionare («legaturile se refac in K-BOT»). Randul nu se scrie in `TZ_PlatiFacturi`. (`AvcPlatiStep.Plan.vb` / `AvcPlatiStep.vb`.)
- Ordin de plata fara `Oper` in Access (6 la LOCAL, 1 la VEN): se aduce ca atare, cu `IdOper` NULL. Ordinul fara numar sau fara data ramane blocaj
  (`TZ_OPuri.NrOP` si `DataOP` sunt NOT NULL; 12 la ISJ, `NrOP` gol). Script nou `sql/AVACONT/IntroducereDate/Operatii/ME01_46_opuri_fara_operatie.sql`
  (`TZ_OPuri.IdOper` NULL-able; rulat de operator pe AVACONT_SURSA, apoi «Sincronizare schema»); fara el verificarea blocheaza cu numele scriptului.
- Neterminat: legaturile `EF_PrimiteOperatii` (EFT_O) care blocheaza legaturile din Access (166). Cerere: importul sa le stearga si sa le puna pe cele din Access.
  Implementarea cere o modificare in `KBot.Migrator\EFactura` (`EfImporter`, `EfTargetMatch`) si un `DELETE` pe `EF_PrimiteOperatii`; nu s-a facut, modificarea a fost oprita.

Test: `dotnet build AVC.Migrator.vbproj`: 0 erori, 0 avertismente. **Nerulat**.

## 02.12.2026 - regula speciala: numarul ordinului din intervalul documentului

Cerere: ordinele fara `NrOP` care au `Oper` iau numarul din intervalul documentului operatiei lor. Verificata pe `Simache_ISJ` inainte de cod:
operatia 526 are documentul `970 - 970` (1 ordin, IDOP 875), operatia 530 are `980 - 990` (11 ordine, IDOP 885-895); ordinele vecine au 960-969
(op 524) si 971-979 (op 528), deci intervalele completeaza exact golurile; OPME 26 are `NrRec` 11, OPME 28 are 1.

- Formatul real are spatii in jurul liniutei («980 - 990»); expresia este `^\s*([0-9]+)\s*-\s*([0-9]+)\s*$`.
- Numarul de numere din interval este `ultimul - primul + 1` (990 - 980 = 10, dar sunt 11 numere), egal cu numarul de randuri din `OPuri` pe acea operatie.
- Regula se aplica numai cand TOATE ordinele operatiei sunt fara numar; numerele se dau in ordinea `IDOP` ASC. Un numar dat care exista deja la alt ordin din unitate
  blocheaza (refuz numit). Fara potrivire, ordinul ramane fara numar si este refuzat ca pana acum.
- `AvcPlatiSet.vb` (`FillNumbersFromRange`), `AvcPlatiStep.Plan.vb` / `AvcPlatiStep.vb` (verificarea, atentionare cu operatia, documentul si numerele).
- Nu cere script: `NrOP` ramane NOT NULL.

Test: `dotnet build AVC.Migrator.vbproj`: 0 erori, 0 avertismente. **Nerulat**.

## Solduri pe conturi pe subunitate (02.12.2026)

- Blocker "randuri Access cu sold pe acelasi simbol de cont" (LOCAL + POCU, ambele 02A: 117000002A, 303010002A): un simbol are UN SINGUR rand in
  `TZ_PlanCont` (cheie unica pe `SimbolCont`), dar fiecare unitate are soldul ei. Decizia operatorului: `IdSubunitate` in `TZ_Solduri_Conturi`.
- Script nou (de rulat de operator pe AVACONT_SURSA, dupa `ME01_46_solduri_conturi_parteneri.sql`, apoi sincronizare schema):
  `sql/AVACONT/Configurari/PlanCont/ME01_46_solduri_conturi_subunitate.sql` - coloana `IdSubunitate` (FK `TZ_Subunitati`), cheia unica devine `(An, IdSubunitate, IdCont)`.
  NERULAT. Randurile deja migrate intr-o baza de unitate (ex. 000_DEMO: 33) se sterg odata cu migrarea de la zero.
- `PYTHON/routes/avacont/configurari/plan_cont/solduri.py`: GET filtreaza pe `IdSubunitate` (nu mai pe sursa+sector); POST cere `idsubunitate`, 404 pentru subunitate necunoscuta.
- Client: `IConturiApi.SaveSoldAsync(k_idSubunitate, k_sold, k_an, ct)`, `ApiClient.Conturi.vb` (`idsubunitate` in corp), apelurile din `PlanContConturiView` si `PlanContSolduriView` trimit subunitatea de pe ecran.
- `AvcSoldContStep` (AVC.Migrator): sold pe subunitatea unitatii (`AvcSubunitStore.UnitMap`), depinde si de pasul `Subunitati`; blocajul "acelasi simbol" se da doar pentru
  doua randuri ale ACELEIASI unitati; sold existent cautat dupa (subunitate, cont); unitate fara subunitate = blocaj `SUBUNITATE_LIPSA`.
- Build: AVC.Migrator si KBot.App 0 erori / 0 avertismente. Nimic rulat (nici scriptul, nici «Verifica»).

## AVC.Migrator nu mai depinde de KBot.Migrator; EFT_O inlocuieste legaturile vechi (02.12.2026)

- Decizia operatorului: codul folosit din KBot.Migrator se muta in AVC.Migrator. Mutat in `src/AVC.Migrator/Core/`: `Access/` (AccessProvider, AccessSchema, AccessTableReader, CaiRegistry),
  `Dump/SqlDumpWriter`, `MariaDb/TargetServer`, `EFactura/` (importul E-Factura, fara schimbari de comportament), `Transfer/` (Finding + VerificationReport fara plan de proprietate,
  ClasificatieDerived, CodFiscalRegistry, PartnerAccounts redus la Compact/IsIban, ValueConverter redus la ToLiteral). Nu s-au copiat TransferRunner, Verifier, TableMaps, formularul etc.
- Referinta de proiect spre KBot.Migrator scoasa din `AVC.Migrator.vbproj`, toate `Imports KBot.Migrator` sterse, blocul de curatare din `publish-avc-migrator.ps1` scos.
  KBot.Migrator, VRC.Migrator, ADE.Migrator raman neatinse.
- EFT_O: legaturile din MariaDB FARA numar din Access care au acelasi numar (IdOperatiePrimita) pe aceeasi factura ca o legatura din Access nu mai blocheaza:
  se sterg (doar acestea) si se scriu cele din Access (`EfImporter.ReplaceClashingLinks`, `EfTargetMatch.ReleaseLink`); atentionare cu numarul lor; verificarea nu sterge nimic.
  Celelalte legaturi fara numar din Access raman.
- Build AVC.Migrator: 0 erori, 0 avertismente. Nimic rulat.

## Legatura e-factura - operatie: doar EFT_O (02.12.2026)

- Decizia operatorului: `Oper.IDEFT` din Access nu se mai foloseste; legatura dintre e-factura si operatie este EFT_O si atat.
- `AvcEftLinks.Check`: scos blocajul «Operatii cu e-factura in Oper.IDEFT a caror legatura nu vine prin EFT_O»; `AvcOperRow.IdEft` si citirea lui din `Oper` scoase.
- Formatul fisierului de citire salvat trece la `AVC.Migrator/Citire/2` (randurile `Oper` nu mai au `IdEft`): o citire salvata inainte se reface cu «Citeste unitatile bifate» si se salveaza din nou.
- Build AVC.Migrator 0 erori / 0 avertismente. Nimic rulat.

- Rezultat (operator, 02.12.2026): migrarea a rulat cu succes dupa «Verifica» fara blocaje. Ramas deschis: «Verifica» dupa incarcarea unei citiri salvate (se asteapta textul erorii).
