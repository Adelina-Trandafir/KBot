# SLICE-EXT0-02 - «Vizualizare» / «Documente» in vederea Extrase

Cererea operatorului, 10.12.2026. Familia EXT0 (extrase de cont), automata.

## Ce s-a schimbat si de ce

- In vederea **Extrase** (nu in fereastra «Extrase de cont»), deasupra primului tabel, e o bara de file ca la DDF si ORD:
  **Vizualizare** (tabelele de pana acum) si **Documente**.
- **Documente** (corectat de operator, 10.12.2026): PDF-ul ia TOATA zona de sub file, de sus pana jos (tabelele se ascund,
  ca la DDF / ORD); se deschide PDF-ul ORIGINAL, semnat, al extrasului ales, in `ReaderHostPreview` (PDFV2), ca la DDF / ORD.
  Fara generare, fara semnare, fara incarcare pe server.
- Sursa PDF-ului: aceeasi ca la «Deschide extrasul» (EXT0-01) - copia de pe server prin cache-ul din folderul de extrase
  (suma se verifica fata de server), altfel fisierul de pe acest calculator, altfel un mesaj pe suprafata PDF.
- Revenirea la «Vizualizare», golirea datelor, schimbarea vederii sau a paginii (`IPutAway` / `IReleasesDocument`, ca
  OrdView) inchid documentul: Adobe nu ramane deschis cat nu se uita nimeni.
- Consecinta: PDF-ul e al extrasului selectat in grilele ascunse; la clic pe o luna / «Toate extrasele» e primul antet din lista.
  Alt extras se alege trecand pe «Vizualizare». (Fara lista de documente ca la ORD pe noduri-grup; neceruta.)

## Fisiere atinse

- `src/KBot.App/Views/Comune/Extrase/ExtrasePanel.Designer.vb` (`navSub`, `previewPdf`), `ExtrasePanel.vb` (apeluri),
  `ExtrasePanel.Document.vb` (nou: logica filelor si a PDF-ului), `ExtrasPdfActions.vb` (`ResolveAsync`, `MissingMessage`).
- `src/KBot.App/KBotForm/Views/ExtraseView.vb` (resolver, `IReleasesDocument`, `IPutAway`), `KBot.App.vbproj`
  (`Compile Update` pentru `ExtrasePanel.Document.vb`).
- Ajutor 0000-251: `contabil/vederi/extrase.md`, `help-version.txt`.

## Rezultate

- `dotnet build src/KBot.App` (in folder de iesire separat, aplicatia rula si tinea fisierele): 0 avertismente, 0 erori.
- Nerulat in aplicatie, teste nerulate (nu s-au cerut).

## Neverificat / amanat

- Neprobat pe ecran: deschiderea PDF-ului in fila Documente, schimbarea extrasului, revenirea la Vizualizare, punerea deoparte.
- `ExtrasePanel.vb` contine si modificarile altui task (ordinea cronologica a arborelui, KM01-01).
- Nimic comis.
