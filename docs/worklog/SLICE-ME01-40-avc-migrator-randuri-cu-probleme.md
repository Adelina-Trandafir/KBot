# SLICE-ME01-40 - AVC.Migrator: ferestrele «Randuri cu probleme» si «Tabele citite»

Data: 26.11.2026. Cereri: un raport care deschide o grila cu tabelul si datele din Access care ridica erori sau atentionari;
apoi «o optiune sa pot vedea intr-un dgv toate tabelele citite», autosize pe coloane care sa includa antetul cu tot cu locul
iconitei de filtrare, iconita de filtrare doar la hover.
Ferestrele sunt WinForm cu controalele custom (`KBotDataView`, `KBotComboBox`); varianta pagina web + WebView2 nu s-a facut.

## Ce s-a facut si de ce

### Citirea
- Toti pasii citesc tabelele Access prin `AvcAccessReader`, care copiaza fiecare rand PE MASURA CE il citeste, cu toate
  coloanele cerute (`AvcSourceRows.vb`: `AvcSourceTable`, `AvcSourceRow`). Nu exista a doua citire din fisier. O valoare pe
  care driverul n-o poate da apare «(valoare necitibila)» (cu diacritice pe ecran) si intra in jurnalul de erori.
- `AvcContext.ReadLog` (`AvcReadLog.vb`) tine tabelele citite, cu pasii care le-au citit; un tabel citit de mai multi pasi
  se tine o singura data. O citire oprita inainte de capat ramane marcata ca intrerupta.
- Intra si randurile pe care un pas le sare, si tabelele goale.

### «Tabele citite»
- Buton activ dupa «Citeste», daca s-a retinut cel putin un tabel.
- `AvcTablesForm`: sus tabelele (unitate, tabel, randuri, coloane, citire: toate coloanele / doar coloanele cerute /
  intrerupta, pasul), jos randurile celui ales.

### «Randuri cu probleme»
- Constatarile tineau doar text (lista de detaliu taiata la 200 / 30 / 400 de randuri), fara randul Access.
- Fiecare pas leaga randurile de constatare in locul in care le respinge (`AvcContext.FindingRows`); nimic nu se cauta dupa
  textul mesajului. Randurile nu sunt taiate. Runner-ul tine minte pasul fiecarei constatari.
- Randuri legate: plan de conturi, solduri pe parteneri, jurnale, cod client (neimperecheate, prea lungi), sabloane de
  operatii (antet + linii), sabloane de salarii (articol + linii; state 10.03.06), partenerii creati pentru sabloane, operatii
  (rand `Oper` / `Documente` + liniile `Debit` / `Credit` in cauza + partenerul din Access), plati (`OPuri`, `PlatiFacturi`,
  `Scheme` + `LEGUNIT`). La doua ordine pe aceeasi operatie apare si cel pastrat; la alocarile cu ordin ambiguu apar si ordinele.
- Fara randuri (apar in lista, grila de jos goala): tabel / coloana lipsa, subunitate lipsa, pas nebifat, date deja in tinta,
  pasul «Subunitati», E-Factura (constatarile vin doar ca text din `KBot.Migrator`).
- `AvcRowsForm`: sus erorile, apoi atentionarile (icona de severitate, pas, constatare, numar de randuri atasate); jos
  randurile celei alese: «Unitate» + coloanele din Access, un tabel odata (combo).
- Buton activ dupa «Verifica» daca exista cel putin o eroare sau atentionare.

### Grila
- Ambele ferestre umplu grila de randuri prin `Views/AvcAccessGrid.vb`: datele fara ora (`dd.MM.yyyy`), Yes/No ca Da / Nu.
  Palnia de filtrare apare doar la hover (`FilterIconVisibility = OnHover`) pe toate grilele celor doua ferestre.
- `KBot.Controls` (FileVersion 1.85.8.0), pentru TOATE grilele: latimea masurata a unei coloane numara si retragerea mai mare
  de pe latura cu pictograme (titlul pierdea 4 px logici si iesea taiat cu «...»), iar latimea masurata se rotunjeste in sus
  (la 150 % putea iesi cu un pixel mai mica).

- Clasele de model ale pasului «Operatii» sunt in `AvcOperatiiPlan.vb` (fisierul pasului trecea de 700 de linii).

## Fisiere
- NOI in `src/AVC.Migrator/`: `AvcSourceRows.vb`, `AvcAccessReader.vb`, `AvcReadLog.vb`, `Views/AvcRowsForm.vb` + `.Designer.vb`,
  `Views/AvcTablesForm.vb` + `.Designer.vb`, `Views/AvcAccessGrid.vb`, `Views/AvcSeverityIcons.vb`,
  `Views/AvcMigratorForm.Rows.vb`, `IntroducereDate/Operatii/AvcOperatiiPlan.vb`
- `AvcContext.vb`, `AvcRunner.vb`, `AVC.Migrator.vbproj`, `Views/AvcMigratorForm.vb`, `Views/AvcMigratorForm.Designer.vb`
- `Configurari/`: `Jurnale/AvcJurnaleStep.vb`, `PlanCont/AvcPlanContSet.vb`, `AvcPlanContStep.vb`, `AvcParteneriSiStep.vb`,
  `Parteneri/AvcParteneriCodClientStep.vb`, `AvcPartnerEnsure.vb`, `SablonOperatii/AvcSablonOperatiiStep.vb`,
  `SablonSalarii/AvcSablonSalariiStep.vb`, `AvcSal100306.vb`
- `IntroducereDate/`: `Operatii/AvcOperatiiSet.vb`, `AvcOperatiiStep.vb`, `Plati/AvcPlatiSet.vb`, `AvcPlatiStep.vb`,
  `EFactura/AvcEFacturaStep.vb`
- `src/KBot.Controls/`: `DataView/KBotDataView.HeaderIcons.vb`, `KBotDataView.AutoSize.vb`, `KBotDataColumn.vb`,
  `KBot.Controls.vbproj`

## Test
- `dotnet build` pentru `AVC.Migrator.vbproj` si `KBot.App.vbproj`: 0 erori, 0 avertismente. Nimic rulat, ferestrele
  nevazute pe ecran.

## Neverificat / amanat
- Netestat pe date: citirea cu retinerea tuturor randurilor, cele doua ferestre, butoanele noi (designerul formei principale e
  salvat la 144 dpi; latimile 180 si 230 sunt alese fara a fi vazute), latimile coloanelor dupa schimbarea din grila.
- Nu apar in «Tabele citite»: registrul `cale.accdb` (citit inainte de «Citeste») si ce citeste `KBot.Migrator` pentru
  E-Factura (din `EFT` pasul citeste aici toate randurile, pentru numarare).
- Citirea tine in memorie toate randurile tuturor tabelelor citite; la fisiere mari fereastra poate raspunde incet.
- E-Factura fara randuri la constatari: cere schimbare si in `KBot.Migrator`.
- Motivul pe fiecare rand (de ce a fost lasat un sablon, ce valoare lipseste la un cont) ramane in raportul HTML.
- Nimic salvat in git.
