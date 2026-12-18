# SLICE-ME01-61 - AVC.Migrator: o evidentiere legata de mai multe e-facturi, factura care ramane o alege operatorul

18.12.2026. Cerere: «o singura operatie contabila de evidentiere poate avea mai multe e-facturi in Access»; migrarea se oprea cu
blocajul «operatii de evidentiere legate de mai multe e-facturi» si raporta o singura operatie, desi erau cel putin doua.
Alegerea facuta cu operatorul: K-BOT pastreaza O SINGURA legatura pe evidentiere (regula «o factura = o evidentiere» ramane,
fluxul de migrare nu se schimba); o fereastra noua, ca «Pregatire furnizori», lasa operatorul sa aleaga factura care ramane.

## Ce s-a facut si de ce
- **Tabel nou `EF_PrimiteOperatiiExcluse`** (`sql/ME01_61_ef_legaturi_excluse.sql`, de rulat de mana pe AVACONT_SURSA): cheia = `IDEFTO`
  (cheia randului din `EFT_O`), unitatea (FK `Unitati`, RESTRICT), operatia si factura Access, fraza citita de operator, utilizatorul,
  `CreatedAt` / `UpdatedAt`. Nu exista alt tabel de decizii care sa se potriveasca (`FX_Alegeri_Unitate` are alta cheie si alt sens).
  Golirea contabila (`avacont_wipe.py`) goleste doar `EF_PrimiteOperatii`, deci deciziile raman.
- **Importatorul** (`EfModels.vb`, `EfImporter.vb`): `EfImportOptions.ExcludedLinks`; un rand `EFT_O` din lista nu se aduce, ramane in
  «Detalii E-Factura» ca «Lasat deoparte» cu motivul.
- **Pasul E-Factura** (`AvcEFacturaStep.vb`): citeste deciziile pe conexiunea de verificare / scriere (si pe tranzactia migrarii),
  le da importatorului si verificarilor; `ChoiceSituations` ofera ferestrei datele citite de «Citeste».
- **Verificarea** (`AvcFacturaPrimita.CheckAccess`): citeste TOATE randurile `EFT_O` ale fisierului, nu doar legaturile pe care le-ar
  scrie importul (asa nu mai lipseste nicio operatie din raport), scoate randurile deja lasate deoparte si numeste fiecare factura
  (numar, data, furnizor, suma). Blocajul ramane pana alege operatorul. `AvcEftLinks.Check` nu mai socoteste «pierdut» un rand lasat
  deoparte de operator.
- **Raportul** (`AvcEfLinkChoices.Findings`): constatare informativa cu o fraza pentru fiecare legatura lasata deoparte: factura (numar,
  data, furnizor, CUI, suma), operatia (numar, nota, document), factura care ramane, plata care ramane pe ea.
- **Fereastra «Legaturi e-factura»** (`AvcEfLinksForm`, buton nou in bara de actiuni, activ dupa «Citeste»; lanturile de latimi ale barei
  au fost strans ajustate ca sa incapa): sus operatiile, jos facturile operatiei selectate (parte din doua panouri redimensionabile),
  dedesubt faptele operatiei. Propunerea vine din furnizorul de pe operatie: partenerul de pe creditul contului 401 al evidentierii, altfel
  de pe debitul lui 401 al platii, potrivit pe CUI; unde nu se gaseste partener nu se propune nimic, iar orice alegere se poate schimba.
  `Oper.IDEFT` NU se foloseste (regula operatorului din 02.12.2026). Nimic nu se scrie pana la «Salveaza alegerile»; Access nu se schimba.
- Salvarea scrie pe loc (INSERT ... ON DUPLICATE KEY UPDATE), scoate randurile facturii pastrate si ale unei alegeri retrase, intr-o
  tranzactie.

## Verificat pe datele reale (doar citire)
- `ef_2026.accdb` / `baza2026.accdb` (unitatea 126): doua operatii cu mai multe facturi, 534 (facturile 1177 si 1178) si 608 (1216 si
  1220). Furnizorul de pe creditul lui 401: 534 = Avatar Soft (CUI 21015411) = factura 1177; 608 = ALITAN (CUI 30767928) = factura 1220;
  cele doua facturi Movilift (484 lei) nu se potrivesc, deci propunerea ar fi corecta in ambele cazuri. Operatia 534 are plata 573 de
  700 lei, care ramane pe 1177.

## Fisiere
- `sql/ME01_61_ef_legaturi_excluse.sql` (nou)
- `src/AVC.Migrator/IntroducereDate/EFactura/AvcEfLinkChoices.vb`, `AvcEfLinkChoices.Build.vb` (noi), `AvcEFacturaStep.vb`, `AvcEftLinks.vb`
- `src/AVC.Migrator/IntroducereDate/Plati/AvcFacturaPrimita.vb`
- `src/AVC.Migrator/Core/EFactura/EfModels.vb`, `EfImporter.vb`
- `src/AVC.Migrator/Views/AvcEfLinksForm.vb`, `AvcEfLinksForm.Designer.vb`, `AvcMigratorForm.EfLinks.vb` (noi), `AvcMigratorForm.vb`,
  `AvcMigratorForm.Designer.vb`, `AVC.Migrator.vbproj`
- Copii pentru anulare: `_undo/ME01-61/` (`undo.ps1`).

## Test
- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat (fereastra neasezata pe ecran, scriptul SQL nerulat).
- Nimic de Python: serverul nu s-a atins.

## Neverificat / amanat
- Scriptul SQL nu s-a rulat; fereastra nu s-a deschis (are `SplitContainer` scris de mana: la prima deschidere se verifica ca nu da eroare de
  `SplitterDistance`, buildul nu o prinde). Latimile butoanelor din bara de actiuni sunt ajustate din cifre, nevazute.
- «Verifica» / «Migreaza» cu deciziile: de probat pe o baza cu facturi deja migrate.
- Alocarile unei plati pe o evidentiere cu mai multe facturi raman fara factura atribuita daca operatorul nu alege (comportament neschimbat;
  serverul se poarta deja la fel, `NoteC_plati.py` neatins).
- Nu e ajutor de actualizat: AVC.Migrator nu are pagina in ajutorul aplicatiei.
- Nimic salvat in git.
