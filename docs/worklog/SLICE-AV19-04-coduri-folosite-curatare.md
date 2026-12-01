# SLICE-AV19-04 — numai codurile folosite, burse `Tip` 3, conturile pe furnizor, curatare (01.12.2026)

Plan: [`docs/PLANS/PLAN_FURNIZORI.md`](../PLANS/PLAN_FURNIZORI.md), §5, §6.2, §6.3, §6.5, §11.

## Hotarari ale Adelinei (01.12.2026, scrise si in plan)

- `Parteneri_Conturi`: coloana `CodFiscal` se scoate, apare `IdFurnizor` (cheie straina `RESTRICT`).
- Curatarea: buton separat in `AVC.Migrator`; `Parteneri_Anaf`, conturile codului si `Parteneri_Coduri` nu tin un cod.
- Un cod care primeste furnizor isi muta conturile la furnizor (IBAN dublu: ramane unul, indicatorii trec pe el).

## Ce s-a facut

- `sql/AV19_04_01_conturi_furnizor.sql` (**interogare unica**): structura de conturi de mai sus; creeaza tabela si
  `Parteneri_Angajamente_Indicatori.IdCont` unde lipsesc; se opreste daca exista un cont cu titular cod fiscal.
- Codurile folosite (`AvcUsedPartners`): numai ele intra in `Parteneri`; restul sunt listate la «Verifică».
- Randurile noi primesc `IdFurnizor` prin aceeasi cautare exacta (`AvcSupplierLink`): in pasul «Parteneri» si in pasii care
  adauga parteneri (operatii, state, plati). Partenerii creati pentru sabloane (`Tip` 0) nu au furnizor.
- Burse: pas nou «Parteneri de burse (Tip 3)», ascuns cand fisierele nu au `BURSE_COPII`; partenerii noi intra cu 3.
- Conturile (`AvcPartnerAccounts`): titular furnizorul, altfel codul. `KBot.Migrator.PartnerAccounts` nu se mai foloseste
  la scriere (numai verificarea de IBAN).
- «Pregătire furnizori» muta conturile partenerilor cu furnizor; cere structura noua de conturi. Un cont mutat isi pierde
  marcajul «implicit» daca furnizorul are deja unul.
- Buton «Curățare parteneri»: raport, confirmare, stergere intr-o tranzactie serializabila (listele se recitesc in ea si
  nu se sterge nimic nearatat). Il tin pe un cod: orice cheie straina catre `Parteneri` (in afara celor trei),
  `VC_FACTURI.PARTENER_ID`, `EF_FurnizorPartener.IdPartener`, `FX_Extrase.CodPartener` si un cont al lui folosit de un
  indicator al unei legaturi care ramane.
- Refuzuri adaugate de mine (de siguranta): curatarea nu porneste fara niciun partener cu furnizor in baza (toate
  legaturile ar parea fara furnizor) si nici cand un fisier bifat nu are `Debit` sau `Credit`.
- Verificarea migrarii se opreste cu un blocaj cand pasii care scriu parteneri sunt bifati si lipseste structura.

## Viteza migrarii (cerere 01.12.2026, aceeasi felie)

Proba pe `000_DEMO`: migrarea a durat 2 min 23 s, din care operatiile contabile 106 s (3.529 instructiuni trimise cate una, cca 30 ms
fiecare), statele de salarii 18 s, platile 5 s. Nu venea din AV19-04: scrierea rand cu rand exista dinainte.

- `AvcBatch` (+ `AvcRef`): aceleasi INSERT-uri, in aceeasi ordine si tranzactie, trimise cate 200 intr-o cerere; cheia unui rand nou
  ramane intr-o variabila de sesiune a serverului si copiii o numesc (nicio cheie nu se citeste inapoi si nu se presupune).
- Folosit in `AvcOperatiiStep` (note, documente, operatii, debit, credit), `AvcStatSalariiStep` (antet, ANG, linii, EDUSAL) si
  `AvcPlatiStep` (OPME, OP, alocari, setare). Nu s-a atins E-Factura (`EfImporter`, in `KBot.Migrator`) si nici adaugarea rara a
  partenerilor.
- Cost: la un grup refuzat mesajul numeste primul si ultimul rand al grupului, nu pe cel exact (serverul nu spune care); jurnalul
  are toate instructiunile. Estimare nemasurata: sub un minut pentru toata migrarea.
- Neprobat pe server; de comparat jurnalul cu cel din `20261201_210009` (aceleasi tabele, acelasi numar de randuri).

## Fisiere atinse

- Noi: `sql/AV19_04_01_conturi_furnizor.sql`; in `src/AVC.Migrator/`: `Configurari/Parteneri/AvcUsedPartners.vb`,
  `AvcBurseStep.vb`; `Furnizori/AvcSupplierLink.vb`, `AvcSupplierPrep.Accounts.vb`, `AvcPartnerCleanup.vb`,
  `AvcPartnerCleanup.Delete.vb`, `AvcCleanupReport.vb`; `Views/AvcMigratorForm.Cleanup.vb`.
- Schimbate: `AvcParteneriStep.vb`, `AvcPartnerAccounts.vb`, `AvcPartnerEnsure.vb`, `AvcPartnerChanges.vb`, `AvcStep.vb`,
  `AvcContext.vb`, `AvcCatalog.vb`, `AvcRunner.vb`, cele cinci fisiere de pasi (marcajul «scrie parteneri»),
  `Furnizori/AvcSupplierPrep*.vb`, `AvcSupplierData.vb`, `AvcSupplierReport.vb`, `Views/AvcMigratorForm*.vb`,
  `AVC.Migrator.vbproj`, `README.md`, planul.

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 avertismente, 0 erori.
- Nimic rulat (nici scriptul), nevazut pe ecran; niciun test.
- Fara ajutor (unealta nu are ajutor in K-BOT).

## Ramas

- Rulare: intai scriptul, apoi «Pregătire furnizori», migrarea, curatarea, pe `000_DEMO`.
- Conturile aflate deja pe server in `Parteneri.ContIBAN` / `Banca` si `Parteneri_Angajamente_Indicatori.ContBancar`
  nu sunt mutate: script nou in `AV19-05`, rulat odata cu publicarea serverului. O curatare facuta inainte sterge, odata
  cu un cod nefolosit, si contul scris in coloanele lui vechi.
- Serverul din lucru (nepublicat) foloseste inca `Parteneri_Conturi.CodFiscal`: se rescrie in `AV19-05`; nu se publica
  asa.
- Sumele negative (§6.4): neincepute.
