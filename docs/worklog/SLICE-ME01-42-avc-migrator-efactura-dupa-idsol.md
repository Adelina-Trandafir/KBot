# SLICE-ME01-42 - AVC.Migrator: E-Factura cautata in MariaDB dupa id_sol; EFT_O si pentru facturile deja migrate

Data: 26.11.2026. Cerere: «sa se verifice si pe baza mariadb, dupa idsol, daca exista. la majoritatea, au fost migrate cu
vechiul kbot.migrator. daca exista, sa migreze totusi EFT_O». Alegere: la o factura existenta se scrie numai EFT_O.

## Ce s-a facut si de ce
- Importul se baza numai pe numarul din Access (cheia veche): un rand existent sub alt numar putea fi dublat, iar un numar
  ocupat de alt rand facea randul nou sa fie sarit fara mesaj si copiii lui legati la alta factura.
- `EfTargetMatch.vb` (nou, in KBot.Migrator) potriveste INAINTE de copiere: mesaj dupa `IdSol`; factura dupa `IdSol`
  (mai multe pe acelasi `IdSol`: si numarul + codul fiscal al furnizorului, ca preluarea din K-BOT).
- Mesaj / factura existenta: nu se scrie nimic din ea (factura, linii, note, mesaje, CPV, trimitere, legare la receptii);
  `EFT_O` se scrie sub `IdPrimita` din MariaDB. Aceste randuri nu mai intra in «De scris»; constatarile spun cate exista.
- Rand nou al carui numar Access este ocupat in tinta: primeste urmatorul numar liber, copiii il urmeaza (informare).
- BLOCANT, cu randul numit: factura care nu se poate potrivi cu una singura; legatura `EFT_O` care are acelasi numar cu o
  legatura ramasa in tinta (fara `IdOperatieAccess`) pe aceeasi factura.
- Legaturile venite din Access se rescriu complet, ca inainte; cele fara `IdOperatieAccess` raman.
- Partea de facturi emise (clienti, facturi, linii) neschimbata: nu are `id_sol`, ramane pe numarul din Access.

## Legatura plata - factura primita
Regula operatorului: o factura = o evidentiere, doar la facturi; `PlatiFacturi.IDEFT` nu a fost folosit niciodata in Access.
- `IDEFT` nu se mai citeste. `TZ_PlatiFacturi.IdPrimita` se completeaza numai prin operatia de evidentiere:
  `IdEvidentiere` = `EF_PrimiteOperatii.IdOperatie` (`AvcFacturaPrimita.vb`, nou), doar unde este goala si doar la alocarile
  venite din Access. Ruleaza la finalul pasului «Plati» si dupa ce «E-Factura» scrie legaturile.
- BLOCANT: o operatie de evidentiere (nu de plata: `Tip` / `Fel` diferite de «P») legata de doua e-facturi diferite, numita
  in verificarea E-Factura (din Access) si in cea a platilor (din tinta); scrierea o refuza si face rollback.
- Platile din anul anterior (`IdFacturaAA`) si cele fara e-factura raman cu `IdPrimita` gol.

## Fisiere
- `src/KBot.Migrator/`: `EFactura/EfTargetMatch.vb` (nou), `EfImporter.vb`, `EfModels.vb`, `EfTableSpec.vb`,
  `KBot.Migrator.vbproj` (FileVersion 1.23.0.0)
- `src/AVC.Migrator/IntroducereDate/`: `Plati/AvcFacturaPrimita.vb` (nou), `Plati/AvcPlatiStep.vb`, `Plati/AvcPlatiSet.vb`,
  `EFactura/AvcEFacturaStep.vb`

## Test
- `dotnet build` pentru `AVC.Migrator.vbproj` si `KBot.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat.

## Neverificat / amanat
- De probat pe date: «Verifica» si «Migreaza» pe o baza cu facturi migrate de KBot.Migrator.
- Un `IdPrimita` scris intr-o migrare anterioara nu se schimba (migrarea Avacont pleaca de la tabele golite).
- Daca tinta are deja, de la un import vechi, o evidentiere cu doua e-facturi, verificarea platilor blocheaza pana cand
  legaturile sunt rescrise (pasul «E-Factura» rulat singur, dupa corectura in Access).
- `EfImporter.vb` trece de 700 de linii (era deja); codul nou este in fisierul lui.
- Nimic salvat in git.
