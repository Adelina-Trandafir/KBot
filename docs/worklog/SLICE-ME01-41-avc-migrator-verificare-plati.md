# SLICE-ME01-41 - AVC.Migrator: verificarea platilor vede ce vor scrie pasii dinainte

Data: 26.11.2026. Cerere: «repara verificarea sa arate numerele corecte» (cu toti pasii bifati pe o baza goala, «Plati»
raporta toate ordinele si alocarile ca lipsind din `TZ_Oper` si arata «De scris» 0).

## Ce s-a facut si de ce
- «Verifica» nu scrie nimic, iar pasul «Plati» cauta operatiile numai in `TZ_Oper`. «Operatii» nu spunea ce urmeaza sa scrie
  (subunitatile, conturile si jurnalele aveau deja o asemenea lista).
- `AvcContext.PlannedOperations` (unitate Access, `IdOperatie`): o completeaza «Operatii» la verificare, cu operatiile din
  plan; cele respinse nu intra, deci «Plati» le raporteaza in continuare. «Plati» le socoteste prezente (id provizoriu 0).
- Acelasi defect la parteneri: `AvcContext.PlannedPartners` ("IdUnitate|CodPartener"), completat de «Sabloane de operatii» si
  «Sabloane de salarii» (partenerii creati pentru sabloane) si de «Operatii» (partenerii adaugati). Il citesc «Operatii»
  (nu mai anunta ca partener nou unul creat de un sablon) si «Plati» (nu mai raporteaza ordinul ca fara partener).
- Scrierea («Migreaza») este neschimbata: citea deja, in aceeasi tranzactie, ce scrisesera pasii dinainte.

## Fisiere
`src/AVC.Migrator/`: `AvcContext.vb`, `AvcRunner.vb`, `Configurari/Parteneri/AvcPartnerEnsure.vb`,
`IntroducereDate/Operatii/AvcOperatiiStep.vb`, `IntroducereDate/Plati/AvcPlatiStep.vb`

## Test
- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat.

## Neverificat / amanat
- De probat pe date: «Verifica» cu toti pasii bifati.
- Daca «Operatii» se opreste din verificare pe o eroare de structura (tabel / coloana lipsa, state 10.03.06), «Plati» arata
  in continuare operatiile ca lipsind.
- Operatiile cu `IdDocument` fara rand in `Documente` sunt sarite fara mesaj (gasit la citirea codului, neschimbat).
- Nimic salvat in git.

## Continuare (26.11.2026): fereastra «Detalii E-Factura»

Cerere: «vreau sa vad exact pentru fiecare tabel efactura ce a gasit si ce transfera» (randul pasului din grila aduna in
«De scris» toate tabelele, iar «Acum in MariaDB» arata numai clientii).

### Ce s-a facut
- `KBot.Migrator` (FileVersion 1.24.0.0): cu `EfImportOptions.KeepRows`, fiecare `EfTablePlan` tine toate randurile
  privite, cu verdictul (se aduce / exista deja / lasat deoparte / blocat) si motivul (`EfRowTraces.vb`,
  `EfImporter.Rows.vb`). Randurile de verificare (`EfRowDecision`) spun acum de ce. Ce se scrie in MariaDB este neschimbat.
- Partea de emise (`EF_Clienti`, `EF_Facturi`, `EF_FacturiLinii`): in detalii, un rand a carui cheie este deja in tinta
  apare «exista deja» (importul il numara la «de scris» si il lasa neschimbat la scriere).
- Fara tabel Access: `EF_PrimiteReceptii` (un rand pe factura primita noua, legata sau nu, cu motivul). `Clasificatii`
  apare numai cand sunt clasificatii de creat sau care nu se pot crea.
- AVC.Migrator: buton «Detalii E-Factura», activ dupa un «Verifica» care a trecut prin pasul E-Factura. `AvcEfDetailsForm`:
  sus cate un rand pe tabel (citite, se aduc, exista deja, lasate deoparte, blocate, acum in MariaDB), jos randurile celui
  ales, cu «Ce se intampla» (icona) si «De ce» inaintea coloanelor citite din Access.
- `AvcAccessGrid` primeste coloanele dinaintea celor din Access (`AvcLeadingColumn`).
- Numele tabelului Access sta langa cel din MariaDB («EFT ▸ EF_Primite», `EfTablePlan.Label`): in constatarile si rezumatul
  verificarii, in raportul HTML, in mesajele pe tabel ale migrarii si in lista de randuri scrise. Un tabel oprit la o
  verificare de structura isi pastreaza numele Access (nu mai aparea ca «(calculat)»).

### Fisiere
- NOI: `src/KBot.Migrator/EFactura/EfRowTraces.vb`, `EfImporter.Rows.vb`; `src/AVC.Migrator/Views/AvcEfDetailsForm.vb` +
  `.Designer.vb`, `AvcFateIcons.vb`
- `src/KBot.Migrator/`: `EFactura/EfImporter.vb`, `EfModels.vb`, `EfTableSpec.vb`, `EfReceptionLinker.vb`, `KBot.Migrator.vbproj`
- `src/AVC.Migrator/`: `AvcContext.vb`, `AvcRunner.vb`, `IntroducereDate/EFactura/AvcEFacturaStep.vb`, `Views/AvcAccessGrid.vb`,
  `AvcRowsForm.vb`, `AvcMigratorForm.vb`, `AvcMigratorForm.Rows.vb`, `AvcMigratorForm.Designer.vb`

### Test
- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat, fereastra nevazuta pe ecran.

### Neverificat / amanat
- Netestat pe date.
- Partea de emise: un rand cu alta cheie, dar cu aceeasi serie si acelasi numar ca unul din tinta, apare «se aduce», desi
  scrierea il lasa deoparte.
- Nu apar ca randuri completarile facturilor noi: trimiterea la alta factura (`IdPrimitaRef`) si codul CPV de pe linii.
- XML-ul mesajelor nu se citeste la verificare, deci nu apare.
- Randul pasului din grila principala este neschimbat.
- `EfImporter.vb` trecea deja de 700 de linii; codul nou de urmarire este in fisierul lui.
- Nimic salvat in git.
